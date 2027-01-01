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
            ClaimsPrincipal user,
            BookingService bookingService,
            CancellationToken cancellationToken) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            var role = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var items = await bookingService.GetAppointmentsForUserAsync(
                userId, role, propertyListingId, cancellationToken);

            return Results.Ok(items);
        })
        .RequireAuthorization()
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

        group.MapPost("/{id:int}/confirm", async (
            int id,
            ClaimsPrincipal user,
            BookingService bookingService,
            CancellationToken cancellationToken) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            var result = await bookingService.ConfirmAppointmentAsync(
                id, userId, user.IsInRole("Admin"), cancellationToken);

            return ToActionResult(result);
        })
        .RequireAuthorization(policy => policy.RequireRole("Agent", "Admin"))
        .WithName("ConfirmAppointment");

        group.MapPost("/{id:int}/complete", async (
            int id,
            ClaimsPrincipal user,
            BookingService bookingService,
            CancellationToken cancellationToken) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            var result = await bookingService.CompleteAppointmentAsync(
                id, userId, user.IsInRole("Admin"), cancellationToken);

            return ToActionResult(result);
        })
        .RequireAuthorization(policy => policy.RequireRole("Agent", "Admin"))
        .WithName("CompleteAppointment");

        return app;
    }

    private static IResult ToActionResult(BookingResult result)
    {
        if (result.IsSuccess)
        {
            return Results.Ok(result.Appointment);
        }

        return result.StatusCode switch
        {
            StatusCodes.Status403Forbidden => Results.Forbid(),
            StatusCodes.Status404NotFound => Results.NotFound(new { error = result.Error }),
            _ => Results.Json(new { error = result.Error }, statusCode: result.StatusCode)
        };
    }
}
