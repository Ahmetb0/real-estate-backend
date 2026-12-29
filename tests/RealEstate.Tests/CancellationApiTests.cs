using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Api.Persistence;
using RealEstate.Api.Persistence.Entities;

namespace RealEstate.Tests;

internal static class TestSession
{
    public static async Task<HttpClient> Login(WebApplicationFactory<Program> factory, string role)
    {
        var client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();
        var account = db.Users.Single(u => u.Role == role);
        var password = Guid.NewGuid().ToString("N");
        account.PasswordHash = new PasswordHasher<User>().HashPassword(account, password);
        await db.SaveChangesAsync();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { account.Email, password });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.GetProperty("token").GetString());
        return client;
    }
}

public sealed class CancellationApiTests : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> factory;
    private const string Cancel = "/api/appointments/1/cancel";
    private const string Queue = "/api/appointments/late-cancellations";

    public CancellationApiTests()
    {
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseEnvironment("Testing").UseSetting("ConnectionStrings:DefaultConnection",
                $"Data Source={path};Pooling=False"));
    }

    private async Task SetAppointment(int minutes, AppointmentStatus status = AppointmentStatus.Confirmed, int agent = 1)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();
        var item = db.Viewings.Single(v => v.Id == 1);
        item.StartUtc = DateTime.UtcNow.AddMinutes(minutes);
        item.EndUtc = item.StartUtc.AddHours(1);
        item.Status = status;
        item.AgentId = agent;
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task PropertyManagementRequiresAgentAndCancellationRequiresLogin()
    {
        using var guest = factory.CreateClient();
        using var customer = await TestSession.Login(factory, "Customer");
        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.PostAsync(Cancel, null)).StatusCode);
        foreach (var verb in new[] { HttpMethod.Get, HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete })
        {
            var url = verb == HttpMethod.Put || verb == HttpMethod.Delete ? "/api/properties/1" : "/api/properties";
            Assert.Equal(HttpStatusCode.Unauthorized, (await guest.SendAsync(new(verb, url))).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await customer.SendAsync(new(verb, url))).StatusCode);
        }
    }

    [Theory]
    [InlineData("approve", "CANCELLED", AppointmentStatus.Confirmed)]
    [InlineData("reject", "CONFIRMED", AppointmentStatus.Confirmed)]
    [InlineData("reject", "PENDING", AppointmentStatus.Pending)]
    public async Task LateRequestGoesToAssignedAgent(string action, string expected, AppointmentStatus initial)
    {
        using var customer = await TestSession.Login(factory, "Customer");
        using var agent = await TestSession.Login(factory, "Agent");
        await SetAppointment(30, initial);
        var request = await customer.PostAsync(Cancel, null);
        Assert.Equal(HttpStatusCode.Accepted, request.StatusCode);
        Assert.Contains("PENDING_LATE_CANCEL", await request.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.Conflict, (await customer.PostAsync(Cancel, null)).StatusCode);
        Assert.Single(await agent.GetFromJsonAsync<JsonElement[]>(Queue) ?? []);
        var url = $"{Queue}/1/{action}";
        Assert.Equal(HttpStatusCode.Forbidden, (await customer.PostAsync(url, null)).StatusCode);
        var review = await agent.PostAsync(url, null);
        Assert.Equal(HttpStatusCode.OK, review.StatusCode);
        Assert.Contains(expected, await review.Content.ReadAsStringAsync());
        Assert.Empty((await agent.GetFromJsonAsync<JsonElement[]>(Queue))!);
        Assert.Equal(HttpStatusCode.Conflict, (await agent.PostAsync(url, null)).StatusCode);
    }

    [Theory]
    [InlineData("Agent")]
    [InlineData("Customer")]
    public async Task EarlyCancellationIsFinal(string role)
    {
        using var client = await TestSession.Login(factory, role);
        await SetAppointment(180);
        var response = await client.PostAsync(Cancel, null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("CANCELLED", await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsync(Cancel, null)).StatusCode);
    }

    [Fact]
    public async Task AgentAccountIdDoesNotGrantAccessToAnotherAgentWithSameNumericId()
    {
        using var agent = await TestSession.Login(factory, "Agent");
        using var customer = await TestSession.Login(factory, "Customer");
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();
            var other = new User { Role = "Agent", Email = "other@example.test", FullName = "Other Agent" };
            db.Users.Add(other);
            await db.SaveChangesAsync();
            db.Agents.Single(a => a.Id == 2).UserId = other.Id;
            await db.SaveChangesAsync();
        }
        await SetAppointment(30, agent: 2);
        Assert.Equal(HttpStatusCode.Forbidden, (await agent.PostAsync(Cancel, null)).StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, (await customer.PostAsync(Cancel, null)).StatusCode);
        Assert.Empty((await agent.GetFromJsonAsync<JsonElement[]>(Queue))!);
        Assert.Equal(HttpStatusCode.Forbidden, (await agent.PostAsync($"{Queue}/1/approve", null)).StatusCode);
    }

    [Fact]
    public async Task MissingReviewerLeavesAppointmentUnchanged()
    {
        using var customer = await TestSession.Login(factory, "Customer");
        await SetAppointment(30, agent: 2);
        Assert.Equal(HttpStatusCode.Conflict, (await customer.PostAsync(Cancel, null)).StatusCode);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();
        Assert.Equal(AppointmentStatus.Confirmed, db.Viewings.Single(v => v.Id == 1).Status);
    }

    [Fact]
    public async Task UnrelatedCustomerCannotCancelEvenWithForgedHeaders()
    {
        using var client = factory.CreateClient();
        var credentials = new { fullName = "Other", email = "other@example.test", password = Guid.NewGuid().ToString("N") };
        (await client.PostAsJsonAsync("/api/auth/register", credentials)).EnsureSuccessStatusCode();
        var login = await client.PostAsJsonAsync("/api/auth/login", credentials);
        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.GetProperty("token").GetString());
        client.DefaultRequestHeaders.Add("X-User-Id", "1");
        client.DefaultRequestHeaders.Add("X-Role", "Agent");
        await SetAppointment(180);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsync(Cancel, null)).StatusCode);
    }

    public void Dispose()
    {
        factory.Dispose();
        File.Delete(path);
    }
}
