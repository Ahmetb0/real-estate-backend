using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Authorization;
using RealEstate.Api.Persistence;
using RealEstate.Api.Persistence.Entities;
using RealEstate.Core.Authorization;

namespace RealEstate.Api.Endpoints;

public static class CancellationEndpoints
{
    public static void MapCancellationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/appointments").RequireAuthorization();
        group.MapPost("/{id:int}/cancel", Cancel);
        var reviews = group.MapGroup("/late-cancellations")
            .RequireAuthorization(policy => policy.RequireRole("Agent", "Admin"));
        reviews.MapGet("/", ListPending);
        reviews.MapPost("/{id:int}/approve", (int id, ClaimsPrincipal user, RealEstateDbContext db, CancellationToken ct)
            => Review(id, user, db, true, ct));
        reviews.MapPost("/{id:int}/reject", (int id, ClaimsPrincipal user, RealEstateDbContext db, CancellationToken ct)
            => Review(id, user, db, false, ct));
    }

    private static async Task<IResult> Cancel(int id, ClaimsPrincipal user, RealEstateDbContext db,
        AppointmentCancellationAccess access, CancellationToken ct)
    {
        var item = await db.Viewings.Include(v => v.Agent).SingleOrDefaultAsync(v => v.Id == id, ct);
        if (item is null) return Results.NotFound();

        var agentUserId = item.Agent is { IsActive: true, UserId: int uid } ? uid : 0;
        var decision = access.Evaluate(user, item.CustomerUserId, agentUserId,
            DateTime.SpecifyKind(item.StartUtc, DateTimeKind.Utc));
        if (decision == CancellationDecision.Unauthenticated) return Results.Unauthorized();
        if (decision == CancellationDecision.Forbidden) return Results.Forbid();
        if (decision == CancellationDecision.AlreadyStarted ||
            item.Status is not (AppointmentStatus.Confirmed or AppointmentStatus.Pending))
            return Results.Conflict();

        if (decision == CancellationDecision.PendingLateCancel)
        {
            if (agentUserId == 0 || !await db.Users.AnyAsync(u => u.Id == agentUserId && u.Role == "Agent", ct))
                return Results.Conflict(new { error = "No active agent account is linked to this appointment." });

            item.StatusBeforeLateCancel = item.Status;
            item.Status = AppointmentStatus.PendingLateCancel;
        }
        else
        {
            item.Status = AppointmentStatus.Cancelled;
        }
        return await Save(db, item, ct);
    }

    private static async Task<IResult> ListPending(ClaimsPrincipal user, RealEstateDbContext db, CancellationToken ct)
    {
        var uid = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var isAdmin = user.IsInRole("Admin");
        var query = db.Viewings.Where(v => v.Status == AppointmentStatus.PendingLateCancel);

        if (!isAdmin)
        {
            query = query.Where(v => v.Agent != null && v.Agent.IsActive && v.Agent.UserId == uid);
        }

        return Results.Ok(await query
            .OrderBy(v => v.StartUtc)
            .Select(v => new { v.Id, v.PropertyListingId, v.StartUtc, Status = "PENDING_LATE_CANCEL" })
            .ToListAsync(ct));
    }

    private static async Task<IResult> Review(int id, ClaimsPrincipal user, RealEstateDbContext db,
        bool approve, CancellationToken ct)
    {
        var item = await db.Viewings.Include(v => v.Agent).SingleOrDefaultAsync(v => v.Id == id, ct);
        if (item is null) return Results.NotFound();
        var isAdmin = user.IsInRole("Admin");
        if (!isAdmin && (item.Agent is not { IsActive: true, UserId: int uid } ||
            uid.ToString() != user.FindFirstValue(ClaimTypes.NameIdentifier))) return Results.Forbid();
        if (item.Status != AppointmentStatus.PendingLateCancel ||
            item.StatusBeforeLateCancel is not (AppointmentStatus.Pending or AppointmentStatus.Confirmed))
            return Results.Conflict();

        item.Status = approve ? AppointmentStatus.Cancelled : item.StatusBeforeLateCancel.Value;
        item.StatusBeforeLateCancel = null;
        return await Save(db, item, ct);
    }

    private static async Task<IResult> Save(RealEstateDbContext db, ViewingAppointment item, CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Results.Conflict();
        }

        var pending = item.Status == AppointmentStatus.PendingLateCancel;
        var status = pending ? "PENDING_LATE_CANCEL" : item.Status.ToString().ToUpperInvariant();
        return Results.Json(new { item.Id, status }, statusCode: pending ? 202 : 200);
    }
}
