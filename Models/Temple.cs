using System.ComponentModel.DataAnnotations;

namespace TempleCrowdManagement.Models;

public class Temple
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public int? PlaceId { get; set; }

    public Place? Place { get; set; }

    /// <summary>Denormalized display location (place label + optional locality).</summary>
    [Required, MaxLength(300)]
    public string Location { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<VisitBooking> VisitBookings { get; set; } = new List<VisitBooking>();
}
