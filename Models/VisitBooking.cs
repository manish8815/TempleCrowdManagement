using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TempleCrowdManagement.Models;

public class VisitBooking
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public int TempleId { get; set; }

    [ForeignKey(nameof(TempleId))]
    public Temple Temple { get; set; } = null!;

    [DataType(DataType.Date)]
    public DateOnly VisitDate { get; set; }

    [Range(1, 50)]
    public int HeadCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
