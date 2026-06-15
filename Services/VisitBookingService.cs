using Microsoft.EntityFrameworkCore;
using TempleCrowdManagement.Constants;
using TempleCrowdManagement.Data;
using TempleCrowdManagement.Models;
using TempleCrowdManagement.ViewModels;

namespace TempleCrowdManagement.Services;

public class VisitBookingService(ApplicationDbContext db) : IVisitBookingService
{
    public async Task<VisitBooking?> GetUserBookingAsync(string userId, int templeId, DateOnly visitDate, CancellationToken cancellationToken = default)
    {
        return await db.VisitBookings
            .FirstOrDefaultAsync(v => v.UserId == userId && v.TempleId == templeId && v.VisitDate == visitDate, cancellationToken);
    }

    public async Task<(bool Success, string? Error, VisitBooking? Booking)> UpsertBookingAsync(
        string userId,
        VisitBookingFormModel model,
        CancellationToken cancellationToken = default)
    {
        if (model.HeadCount > PrivacyConstants.MaxHeadCountPerSubmission)
            return (false, "Head count cannot exceed 50 per submission.", null);

        if (model.HeadCount < 1)
            return (false, "Head count must be at least 1.", null);

        var templeExists = await db.Temples.AnyAsync(t => t.Id == model.TempleId && t.IsActive, cancellationToken);
        if (!templeExists)
            return (false, "Temple not found.", null);

        var existing = await GetUserBookingAsync(userId, model.TempleId, model.VisitDate, cancellationToken);

        if (existing is null)
        {
            var booking = new VisitBooking
            {
                UserId = userId,
                TempleId = model.TempleId,
                VisitDate = model.VisitDate,
                HeadCount = model.HeadCount,
                CreatedAt = DateTime.UtcNow
            };

            db.VisitBookings.Add(booking);
            try
            {
                await db.SaveChangesAsync(cancellationToken);
                return (true, null, booking);
            }
            catch (DbUpdateException)
            {
                return (false, "You already have a visit entry for this temple on this date.", null);
            }
        }

        existing.HeadCount = model.HeadCount;
        existing.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return (true, null, existing);
    }

    public async Task<(bool Success, string? Error)> CancelBookingAsync(string userId, int bookingId, CancellationToken cancellationToken = default)
    {
        var booking = await db.VisitBookings.FirstOrDefaultAsync(v => v.Id == bookingId && v.UserId == userId, cancellationToken);
        if (booking is null)
            return (false, "Booking not found.");

        db.VisitBookings.Remove(booking);
        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }
}
