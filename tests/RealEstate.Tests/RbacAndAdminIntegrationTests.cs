using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using RealEstate.Api.Services;

namespace RealEstate.Tests;

public sealed class RbacAndAdminIntegrationTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly string _dbPath;
    private readonly WebApplicationFactory<Program> _factory;

    public RbacAndAdminIntegrationTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), $"realestate-rbac-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDirectory);
        _dbPath = Path.Combine(_tempDirectory, "test.db");

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbPath}");
        });
    }

    private static (DateTime StartUtc, DateTime EndUtc) FutureSlot(int daysAhead, int startHourUtc)
    {
        var day = DateTime.UtcNow.AddDays(daysAhead);
        var start = new DateTime(day.Year, day.Month, day.Day, startHourUtc, 0, 0, DateTimeKind.Utc);
        return (start, start.AddHours(1));
    }

    private async Task<HttpClient> LoginWithCredentialsAsync(string email, string password)
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var token = body.GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    [Fact]
    public async Task Customer_AttemptingToConfirmOrCompleteAppointment_ReturnsForbidden()
    {
        using var customerClient = await TestSession.Login(_factory, "Customer");
        var (startUtc, endUtc) = FutureSlot(daysAhead: 8, startHourUtc: 10);

        var createResponse = await customerClient.PostAsJsonAsync(
            "/api/appointments",
            new CreateAppointmentRequest(PropertyListingId: 1, StartUtc: startUtc, EndUtc: endUtc, Notes: "Customer viewing"));
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.NotNull(created);

        var confirmResponse = await customerClient.PostAsync($"/api/appointments/{created.Id}/confirm", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, confirmResponse.StatusCode);

        var completeResponse = await customerClient.PostAsync($"/api/appointments/{created.Id}/complete", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, completeResponse.StatusCode);

        var appointments = await customerClient.GetFromJsonAsync<List<AppointmentResponse>>("/api/appointments");
        Assert.NotNull(appointments);
        var persisted = Assert.Single(appointments, a => a.Id == created.Id);
        Assert.Equal("Pending", persisted.Status);
    }

    [Fact]
    public async Task SeededAdmin_CanLoginWithExpectedCredentials_AndViewConfirmCompleteCancelAppointments()
    {
        using var adminClient = _factory.CreateClient();
        var loginResponse = await adminClient.PostAsJsonAsync(
            "/api/auth/login",
            new { email = "admin@gmail.com", password = "12345678" });
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var loginPayload = await loginResponse.Content.ReadFromJsonAsync<JsonElement>();
        var token = loginPayload.GetProperty("token").GetString();
        var user = loginPayload.GetProperty("user");
        Assert.Equal("Admin", user.GetProperty("role").GetString());
        Assert.Equal("System Admin", user.GetProperty("fullName").GetString());
        Assert.Equal("admin@gmail.com", user.GetProperty("email").GetString());

        adminClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var me = await adminClient.GetFromJsonAsync<JsonElement>("/api/auth/me");
        Assert.Equal("Admin", me.GetProperty("role").GetString());

        // Admin can access property management endpoints.
        var propertiesResponse = await adminClient.GetAsync("/api/properties");
        Assert.Equal(HttpStatusCode.OK, propertiesResponse.StatusCode);

        // Customer books two future appointments.
        using var customerClient = await TestSession.Login(_factory, "Customer");
        var (slot1Start, slot1End) = FutureSlot(daysAhead: 9, startHourUtc: 10);
        var (slot2Start, slot2End) = FutureSlot(daysAhead: 9, startHourUtc: 13);

        var firstCreated = await (await customerClient.PostAsJsonAsync(
            "/api/appointments",
            new CreateAppointmentRequest(1, slot1Start, slot1End, "Slot 1")))
            .Content.ReadFromJsonAsync<AppointmentResponse>();
        var secondCreated = await (await customerClient.PostAsJsonAsync(
            "/api/appointments",
            new CreateAppointmentRequest(3, slot2Start, slot2End, "Slot 2")))
            .Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.NotNull(firstCreated);
        Assert.NotNull(secondCreated);

        // Admin can view all appointments (3 seeded + 2 newly created).
        var allAppointments = await adminClient.GetFromJsonAsync<List<AppointmentResponse>>("/api/appointments");
        Assert.NotNull(allAppointments);
        Assert.Equal(5, allAppointments.Count);
        Assert.Contains(allAppointments, a => a.Id == firstCreated.Id);
        Assert.Contains(allAppointments, a => a.Id == secondCreated.Id);

        // Admin confirms Pending -> Confirmed, then completes Confirmed -> Completed.
        var confirmResponse = await adminClient.PostAsync($"/api/appointments/{firstCreated.Id}/confirm", content: null);
        Assert.Equal(HttpStatusCode.OK, confirmResponse.StatusCode);
        var confirmed = await confirmResponse.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.NotNull(confirmed);
        Assert.Equal("Confirmed", confirmed.Status);

        var completeResponse = await adminClient.PostAsync($"/api/appointments/{firstCreated.Id}/complete", content: null);
        Assert.Equal(HttpStatusCode.OK, completeResponse.StatusCode);
        var completed = await completeResponse.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.NotNull(completed);
        Assert.Equal("Completed", completed.Status);

        // Admin cancels the second appointment and freed slot can be rebooked (DEF-03).
        var cancelResponse = await adminClient.PostAsync($"/api/appointments/{secondCreated.Id}/cancel", content: null);
        Assert.Equal(HttpStatusCode.OK, cancelResponse.StatusCode);
        var cancelBody = await cancelResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("CANCELLED", cancelBody.GetProperty("status").GetString());

        var rebookResponse = await customerClient.PostAsJsonAsync(
            "/api/appointments",
            new CreateAppointmentRequest(3, slot2Start, slot2End, "Rebooked after admin cancellation"));
        Assert.Equal(HttpStatusCode.Created, rebookResponse.StatusCode);
    }

    [Fact]
    public async Task GetAppointments_EnforcesAuthenticationAndRoleScoping()
    {
        using var guestClient = _factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await guestClient.GetAsync("/api/appointments")).StatusCode);

        // Register a second customer who has no bookings yet.
        const string secondEmail = "second.customer@example.test";
        const string secondPassword = "Password123!";
        var regResponse = await guestClient.PostAsJsonAsync(
            "/api/auth/register",
            new { fullName = "Second Customer", email = secondEmail, password = secondPassword });
        Assert.Equal(HttpStatusCode.Created, regResponse.StatusCode);

        using var secondCustomerClient = await LoginWithCredentialsAsync(secondEmail, secondPassword);

        // Second customer cannot see seeded customer's private bookings.
        var beforeBooking = await secondCustomerClient.GetFromJsonAsync<List<AppointmentResponse>>("/api/appointments");
        Assert.NotNull(beforeBooking);
        Assert.Empty(beforeBooking);

        var (startUtc, endUtc) = FutureSlot(daysAhead: 10, startHourUtc: 11);
        var booked = await (await secondCustomerClient.PostAsJsonAsync(
            "/api/appointments",
            new CreateAppointmentRequest(1, startUtc, endUtc, "Private booking")))
            .Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.NotNull(booked);

        // Second customer sees strictly their own booking.
        var afterBooking = await secondCustomerClient.GetFromJsonAsync<List<AppointmentResponse>>("/api/appointments");
        Assert.NotNull(afterBooking);
        Assert.Single(afterBooking);
        Assert.Equal(booked.Id, afterBooking[0].Id);

        // Seeded Agent (linked to AgentId 1) sees only Agent 1's appointments (2 seeded + 1 new), not Agent 2's.
        using var agentClient = await TestSession.Login(_factory, "Agent");
        var agentAppointments = await agentClient.GetFromJsonAsync<List<AppointmentResponse>>("/api/appointments");
        Assert.NotNull(agentAppointments);
        Assert.Equal(3, agentAppointments.Count);
        Assert.All(agentAppointments, a => Assert.Equal(1, a.AgentId));

        // Admin sees all appointments across all customers and agents (3 seeded + 1 new).
        using var adminClient = await LoginWithCredentialsAsync("admin@gmail.com", "12345678");
        var adminAppointments = await adminClient.GetFromJsonAsync<List<AppointmentResponse>>("/api/appointments");
        Assert.NotNull(adminAppointments);
        Assert.Equal(4, adminAppointments.Count);
    }

    [Fact]
    public async Task PublicRegistration_CannotEscalateToAdminRole()
    {
        using var client = _factory.CreateClient();
        const string email = "escalation.attempt@example.test";
        const string password = "Password123!";

        var registerResponse = await client.PostAsJsonAsync(
            "/api/auth/register",
            new { fullName = "Escalation Tester", email, password, role = "Admin" });
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        var registered = await registerResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Customer", registered.GetProperty("role").GetString());

        using var authClient = await LoginWithCredentialsAsync(email, password);
        var me = await authClient.GetFromJsonAsync<JsonElement>("/api/auth/me");
        Assert.Equal("Customer", me.GetProperty("role").GetString());

        Assert.Equal(HttpStatusCode.Forbidden, (await authClient.GetAsync("/api/properties")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await authClient.PostAsync("/api/appointments/2/confirm", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await authClient.PostAsync("/api/appointments/1/complete", null)).StatusCode);
    }

    [Fact]
    public async Task Agent_CanConfirmAndCompleteAssignedAppointment_ButForbiddenForOtherAgentsAppointment()
    {
        using var customerClient = await TestSession.Login(_factory, "Customer");
        using var agentClient = await TestSession.Login(_factory, "Agent");

        var (slotStart, slotEnd) = FutureSlot(daysAhead: 11, startHourUtc: 15);

        // Property 1 belongs to Agent 1 (linked to seeded Agent user).
        var assignedBooking = await (await customerClient.PostAsJsonAsync(
            "/api/appointments",
            new CreateAppointmentRequest(1, slotStart, slotEnd, "For Agent 1")))
            .Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.NotNull(assignedBooking);

        var confirmAssigned = await agentClient.PostAsync($"/api/appointments/{assignedBooking.Id}/confirm", null);
        Assert.Equal(HttpStatusCode.OK, confirmAssigned.StatusCode);
        var confirmed = await confirmAssigned.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.Equal("Confirmed", confirmed!.Status);

        var completeAssigned = await agentClient.PostAsync($"/api/appointments/{assignedBooking.Id}/complete", null);
        Assert.Equal(HttpStatusCode.OK, completeAssigned.StatusCode);
        var completed = await completeAssigned.Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.Equal("Completed", completed!.Status);

        // Property 3 belongs to Agent 2 (NOT linked to seeded Agent 1 user).
        var otherAgentBooking = await (await customerClient.PostAsJsonAsync(
            "/api/appointments",
            new CreateAppointmentRequest(3, slotStart, slotEnd, "For Agent 2")))
            .Content.ReadFromJsonAsync<AppointmentResponse>();
        Assert.NotNull(otherAgentBooking);

        var confirmOther = await agentClient.PostAsync($"/api/appointments/{otherAgentBooking.Id}/confirm", null);
        Assert.Equal(HttpStatusCode.Forbidden, confirmOther.StatusCode);
    }

    [Fact]
    public async Task SeededAgent_CanLoginWithDemoCredentials_AndAccessAssignedAppointmentsOnly()
    {
        using var agentClient = await LoginWithCredentialsAsync("alex.agent@example.test", "12345678");

        var me = await agentClient.GetFromJsonAsync<JsonElement>("/api/auth/me");
        Assert.Equal("Agent", me.GetProperty("role").GetString());
        Assert.Equal("alex.agent@example.test", me.GetProperty("email").GetString());

        var propertiesResponse = await agentClient.GetAsync("/api/properties");
        Assert.Equal(HttpStatusCode.OK, propertiesResponse.StatusCode);

        var ownedProperties = await propertiesResponse.Content.ReadFromJsonAsync<List<RealEstate.Api.Contracts.PropertyResponse>>();
        Assert.NotNull(ownedProperties);
        Assert.Equal(3, ownedProperties.Count);
        Assert.All(ownedProperties, p => Assert.Equal(1, p.AgentId));

        // Agent cannot view, update, or delete another agent's property (Property 3 belongs to Agent 2).
        Assert.Equal(HttpStatusCode.Forbidden, (await agentClient.GetAsync("/api/properties/3")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await agentClient.DeleteAsync("/api/properties/3")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await agentClient.PutAsJsonAsync("/api/properties/3", new
        {
            title = "Unauthorized Edit",
            city = "Istanbul",
            address = "18 Synthetic Market St, Kadikoy, Istanbul",
            price = 1500m,
            areaSqm = 58
        })).StatusCode);

        // Agent can update their own property (Property 1 belongs to Agent 1).
        var ownUpdate = await agentClient.PutAsJsonAsync("/api/properties/1", new
        {
            title = "Alsancak Seafront 2BR Apartment",
            description = "Updated by assigned agent.",
            city = "Izmir",
            address = "101 Sample Promenade Rd, Alsancak, Izmir",
            listingType = "Rent",
            price = 1900m,
            bedrooms = 2,
            areaSqm = 95,
            isAvailable = false
        });
        Assert.Equal(HttpStatusCode.OK, ownUpdate.StatusCode);

        // Admin can still view and manage all 6 properties (including Agent 2's Property 3).
        using var adminClient = await LoginWithCredentialsAsync("admin@gmail.com", "12345678");
        var allProperties = await adminClient.GetFromJsonAsync<List<RealEstate.Api.Contracts.PropertyResponse>>("/api/properties");
        Assert.NotNull(allProperties);
        Assert.Equal(6, allProperties.Count);
        Assert.Equal(HttpStatusCode.OK, (await adminClient.GetAsync("/api/properties/3")).StatusCode);

        var assignedAppointments = await agentClient.GetFromJsonAsync<List<AppointmentResponse>>("/api/appointments");
        Assert.NotNull(assignedAppointments);
        Assert.Equal(2, assignedAppointments.Count);
        Assert.All(assignedAppointments, a => Assert.Equal(1, a.AgentId));

        // Seeded appointment #2 belongs to Agent 2 (Property 3) and must return 403 Forbidden.
        var confirmUnassigned = await agentClient.PostAsync("/api/appointments/2/confirm", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, confirmUnassigned.StatusCode);
    }

    public void Dispose()
    {
        _factory.Dispose();
        SqliteConnection.ClearAllPools();

        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }
}
