using Microsoft.AspNetCore.Identity;

namespace TempleCrowdManagement.Models;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
