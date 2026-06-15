using System.ComponentModel.DataAnnotations;

namespace TempleCrowdManagement.Models;

public class Place
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? State { get; set; }

    [MaxLength(100)]
    public string Country { get; set; } = "India";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Temple> Temples { get; set; } = new List<Temple>();

    public string DisplayLabel =>
        string.IsNullOrWhiteSpace(State)
            ? $"{Name}, {Country}"
            : $"{Name}, {State}, {Country}";
}
