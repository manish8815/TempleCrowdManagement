namespace TempleCrowdManagement.ViewModels;

public class TempleDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly SelectedDate { get; set; }
    public VisitBookingStatusViewModel? UserBooking { get; set; }
    public string? ReturnUrl { get; set; }
}
