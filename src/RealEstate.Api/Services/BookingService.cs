using Microsoft.EntityFrameworkCore;
using RealEstate.Api.Persistence;
using RealEstate.Api.Persistence.Entities;
using RealEstate.Core.Scheduling;

namespace RealEstate.Api.Services;

public sealed record CreateAppointmentRequest(
    int PropertyListingId,
    DateTime StartUtc,
    DateTime EndUtc,
    string? Notes = null);

public sealed record AppointmentResponse(
    int Id,
    int PropertyListingId,
    int AgentId,
    int CustomerUserId,
    string StartUtc,
    string EndUtc,
    string Status,
    string? Notes,
    string CreatedAtUtc);

public sealed record BookingResult(
    bool IsSuccess,
    int StatusCode,
    string? Error = null,
    AppointmentResponse? Appointment = null);

public sealed class BookingService
{
    private readonly RealEstateDbContext _dbContext;
    private readonly BookingConcurrencyGate _concurrencyGate;
    private readonly IOverlapChecker _overlapChecker;
    private readonly TimeProvider _timeProvider;

    public BookingService(
        RealEstateDbContext dbContext,
        BookingConcurrencyGate? concurrencyGate = null,
        IOverlapChecker? overlapChecker = null,
        TimeProvider? timeProvider = null)
    {
        _dbContext = dbContext;
        _concurrencyGate = concurrencyGate ?? new BookingConcurrencyGate();
        _overlapChecker = overlapChecker ?? new OverlapChecker();
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public async Task<IReadOnlyList<AppointmentResponse>> GetAppointmentsAsync(
        int? propertyListingId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Viewings.AsNoTracking().AsQueryable();

        if (propertyListingId.HasValue)
        {
            query = query.Where(v => v.PropertyListingId == propertyListingId.Value);
        }

        var items = await query
            .OrderBy(v => v.StartUtc)
            .ToListAsync(cancellationToken);

        return items.Select(ToResponse).ToList();
    }

    public async Task<IReadOnlyList<AppointmentResponse>> GetAppointmentsForUserAsync(
        int requesterUserId,
        string requesterRole,
        int? propertyListingId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Viewings.AsNoTracking().AsQueryable();

        if (propertyListingId.HasValue)
        {
            query = query.Where(v => v.PropertyListingId == propertyListingId.Value);
        }

        if (string.Equals(requesterRole, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            // Admins can inspect all appointments across the platform.
        }
        else if (string.Equals(requesterRole, "Agent", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(v => v.Agent != null && v.Agent.UserId == requesterUserId);
        }
        else if (string.Equals(requesterRole, "Customer", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(requesterRole, "Client", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(v => v.CustomerUserId == requesterUserId);
        }
        else
        {
            return Array.Empty<AppointmentResponse>();
        }

        var items = await query
            .OrderBy(v => v.StartUtc)
            .ToListAsync(cancellationToken);

        return items.Select(ToResponse).ToList();
    }

    public async Task<BookingResult> ConfirmAppointmentAsync(
        int appointmentId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var appointment = await _dbContext.Viewings
            .Include(v => v.Agent)
            .SingleOrDefaultAsync(v => v.Id == appointmentId, cancellationToken);

        if (appointment is null)
        {
            return new BookingResult(false, StatusCodes.Status404NotFound, "Appointment not found.");
        }

        if (!isAdmin && (appointment.Agent is not { IsActive: true, UserId: int assignedUid } || assignedUid != requesterUserId))
        {
            return new BookingResult(false, StatusCodes.Status403Forbidden, "Only the assigned agent or an admin can confirm this appointment.");
        }

        if (appointment.Status != AppointmentStatus.Pending)
        {
            return new BookingResult(false, StatusCodes.Status409Conflict, "Only pending appointments can be confirmed.");
        }

        appointment.Status = AppointmentStatus.Confirmed;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new BookingResult(false, StatusCodes.Status409Conflict, "Appointment state changed concurrently.");
        }

        return new BookingResult(true, StatusCodes.Status200OK, Appointment: ToResponse(appointment));
    }

    public async Task<BookingResult> CompleteAppointmentAsync(
        int appointmentId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var appointment = await _dbContext.Viewings
            .Include(v => v.Agent)
            .SingleOrDefaultAsync(v => v.Id == appointmentId, cancellationToken);

        if (appointment is null)
        {
            return new BookingResult(false, StatusCodes.Status404NotFound, "Appointment not found.");
        }

        if (!isAdmin && (appointment.Agent is not { IsActive: true, UserId: int assignedUid } || assignedUid != requesterUserId))
        {
            return new BookingResult(false, StatusCodes.Status403Forbidden, "Only the assigned agent or an admin can complete this appointment.");
        }

        if (appointment.Status != AppointmentStatus.Confirmed)
        {
            return new BookingResult(false, StatusCodes.Status409Conflict, "Only confirmed appointments can be completed.");
        }

        appointment.Status = AppointmentStatus.Completed;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return new BookingResult(false, StatusCodes.Status409Conflict, "Appointment state changed concurrently.");
        }

        return new BookingResult(true, StatusCodes.Status200OK, Appointment: ToResponse(appointment));
    }

    public async Task<BookingResult> CreateAppointmentAsync(
        CreateAppointmentRequest request,
        int customerUserId,
        CancellationToken cancellationToken = default)
    {
        var startUtc = NormalizeToUtc(request.StartUtc);
        var endUtc = NormalizeToUtc(request.EndUtc);

        if (endUtc <= startUtc)
        {
            return new BookingResult(false, StatusCodes.Status400BadRequest, "EndUtc must be strictly after StartUtc.");
        }

        if (startUtc <= _timeProvider.GetUtcNow().UtcDateTime)
        {
            return new BookingResult(false, StatusCodes.Status400BadRequest, "Appointment start time must be in the future.");
        }

        var property = await _dbContext.Properties
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.PropertyListingId, cancellationToken);

        if (property is null)
        {
            return new BookingResult(false, StatusCodes.Status404NotFound, "Property listing not found.");
        }

        if (!property.IsAvailable)
        {
            return new BookingResult(false, StatusCodes.Status409Conflict, "This property listing is no longer available for viewing.");
        }

        await _concurrencyGate.WaitAsync(cancellationToken);
        try
        {
            var existingViewings = await _dbContext.Viewings
                .AsNoTracking()
                .Where(v => v.PropertyListingId == property.Id)
                .ToListAsync(cancellationToken);

            // Cancelled appointments release their time slots for subsequent bookings.
            var activeSlots = existingViewings
                .Where(v => !SlotReleasePolicy.IsReleased(v.Status.ToString()))
                .Select(v => new ViewingSlot(
                    NormalizeToUtc(v.StartUtc),
                    NormalizeToUtc(v.EndUtc),
                    v.PropertyListingId))
                .ToList();

            var candidateSlot = new ViewingSlot(startUtc, endUtc, property.Id);

            // Reject overlapping intervals while permitting adjacent time slots.
            if (_overlapChecker.HasOverlap(candidateSlot, activeSlots))
            {
                return new BookingResult(
                    false,
                    StatusCodes.Status409Conflict,
                    "The requested time slot overlaps with an existing appointment.");
            }

            var appointment = new ViewingAppointment
            {
                PropertyListingId = property.Id,
                AgentId = property.AgentId,
                CustomerUserId = customerUserId,
                StartUtc = startUtc,
                EndUtc = endUtc,
                Status = AppointmentStatus.Pending,
                Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.Viewings.Add(appointment);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BookingResult(true, StatusCodes.Status201Created, Appointment: ToResponse(appointment));
        }
        finally
        {
            _concurrencyGate.Release();
        }
    }

    // Normalize all timestamps to UTC ISO-8601 to prevent timezone comparison mismatches (DEF-02).
    public static DateTime NormalizeToUtc(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };

    private static AppointmentResponse ToResponse(ViewingAppointment v) =>
        new(
            v.Id,
            v.PropertyListingId,
            v.AgentId,
            v.CustomerUserId,
            NormalizeToUtc(v.StartUtc).ToString("O"),
            NormalizeToUtc(v.EndUtc).ToString("O"),
            v.Status.ToString(),
            v.Notes,
            NormalizeToUtc(v.CreatedAtUtc).ToString("O"));
}
