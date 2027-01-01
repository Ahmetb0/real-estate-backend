using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Api.Persistence;

namespace RealEstate.Tests;

public sealed class AuthApiTests : IDisposable
{
    private readonly string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> factory;
    private readonly HttpClient client;
    private const string Email = "buyer@example.test";
    private readonly string password = Guid.NewGuid().ToString("N");

    public AuthApiTests()
    {
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseEnvironment("Testing").UseSetting("ConnectionStrings:DefaultConnection",
                $"Data Source={path};Pooling=False"));
        client = factory.CreateClient();
    }

    private Task<HttpResponseMessage> Register() => client.PostAsJsonAsync("/api/auth/register",
        new { fullName = "Test Buyer", email = Email, password, role = "Admin" });

    [Fact]
    public async Task Register_StoresHashAndForcesCustomerRole()
    {
        var response = await Register();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.DoesNotContain("password", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        using var scope = factory.Services.CreateScope();
        var user = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>().Users.Single(u => u.Email == Email);
        Assert.Equal("Customer", user.Role);
        Assert.NotEqual(password, user.PasswordHash);
    }

    [Fact]
    public async Task Register_RejectsNormalizedDuplicate()
    {
        (await Register()).EnsureSuccessStatusCode();
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { fullName = "Other", email = " BUYER@example.test ", password });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData(" ", Email, false)]
    [InlineData("Buyer", "invalid", false)]
    [InlineData("Buyer", Email, true)]
    public async Task Register_RejectsInvalidInput(string fullName, string email, bool shortPassword)
    {
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { fullName, email, password = shortPassword ? "x" : password });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_IssuesBearerToken_RejectsTampering()
    {
        (await Register()).EnsureSuccessStatusCode();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = Email.ToUpperInvariant(), password });
        response.EnsureSuccessStatusCode();
        var token = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString()!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var profile = await client.GetFromJsonAsync<JsonElement>("/api/auth/me");
        Assert.Equal(Email, profile.GetProperty("email").GetString());
        Assert.False(profile.TryGetProperty("passwordHash", out _));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "x" + token);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Profile_RequiresToken() =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);

    [Theory]
    [InlineData(Email)]
    [InlineData("missing@example.test")]
    [InlineData("jordan.customer@example.test")]
    public async Task Login_RejectsWrongPasswordUnknownUserAndSeedHash(string email)
    {
        (await Register()).EnsureSuccessStatusCode();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = password + "!" });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Invalid email or password.", payload.GetProperty("error").GetString());
    }

    public void Dispose()
    {
        client.Dispose();
        factory.Dispose();
        File.Delete(path);
    }
}
