namespace TempleCrowdManagement.ViewModels;

public class VisitBookingStatusViewModel
{
    public bool HasExistingBooking { get; set; }
    public int? BookingId { get; set; }
    public int HeadCount { get; set; }
    public DateOnly VisitDate { get; set; }
}
