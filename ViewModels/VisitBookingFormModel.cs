using System.ComponentModel.DataAnnotations;

namespace TempleCrowdManagement.ViewModels;

public class VisitBookingFormModel
{
    public int TempleId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateOnly VisitDate { get; set; }

    [Required]
    [Range(1, 50, ErrorMessage = "Head count must be between 1 and 50.")]
    public int HeadCount { get; set; }
}
