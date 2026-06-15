using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TempleCrowdManagement.ViewModels.Admin;

public class TempleFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please select a place.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a place.")]
    [Display(Name = "Place")]
    public int PlaceId { get; set; }

    [Required, MaxLength(200)]
    [Display(Name = "Temple name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150)]
    [Display(Name = "Locality / landmark (optional)")]
    public string? Locality { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Display(Name = "Active (visible to public)")]
    public bool IsActive { get; set; } = true;

    public IEnumerable<SelectListItem> Places { get; set; } = Array.Empty<SelectListItem>();
}
