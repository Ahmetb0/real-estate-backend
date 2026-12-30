using System.Security.Claims;
using RealEstate.Api.Services;

namespace RealEstate.Api.Endpoints;

public static class AppointmentEndpoints
{
    public static IEndpointRouteBuilder MapAppointmentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/appointments").WithTags("Appointments");

        group.MapGet("/", async (
            int? propertyListingId,
            BookingService bookingService,
            CancellationToken cancellationToken) =>
        {
            var items = await bookingService.GetAppointmentsAsync(propertyListingId, cancellationToken);
            return Results.Ok(items);
        })
        .WithName("GetAppointments");

        group.MapPost("/", async (
            CreateAppointmentRequest request,
            ClaimsPrincipal user,
            BookingService bookingService,
            CancellationToken cancellationToken) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var customerUserId))
            {
                return Results.Unauthorized();
            }

            var result = await bookingService.CreateAppointmentAsync(request, customerUserId, cancellationToken);
            if (!result.IsSuccess)
            {
                return Results.Json(new { error = result.Error }, statusCode: result.StatusCode);
            }

            return Results.Created($"/api/appointments/{result.Appointment!.Id}", result.Appointment);
        })
        .RequireAuthorization()
        .WithName("CreateAppointment");

        return app;
    }
}
