using System.ComponentModel.DataAnnotations;

namespace TempleCrowdManagement.ViewModels.Admin;

public class PlaceFormViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    [Display(Name = "City / area name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "State / region")]
    public string? State { get; set; }

    [Required, MaxLength(100)]
    public string Country { get; set; } = "India";

    [Display(Name = "Active (visible to public)")]
    public bool IsActive { get; set; } = true;
}
