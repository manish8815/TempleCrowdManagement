using TempleCrowdManagement.Models;
using TempleCrowdManagement.ViewModels;

namespace TempleCrowdManagement.Services;

public interface IVisitBookingService
{
    Task<VisitBooking?> GetUserBookingAsync(string userId, int templeId, DateOnly visitDate, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error, VisitBooking? Booking)> UpsertBookingAsync(string userId, VisitBookingFormModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> CancelBookingAsync(string userId, int bookingId, CancellationToken cancellationToken = default);
}
