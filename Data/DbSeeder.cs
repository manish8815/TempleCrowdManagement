using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TempleCrowdManagement.Constants;
using TempleCrowdManagement.Models;
using TempleCrowdManagement.Services;

namespace TempleCrowdManagement.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.MigrateAsync();

        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "admin@temple.local";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                DisplayName = "System Admin"
            };
            await userManager.CreateAsync(admin, "Admin@12345");
            await userManager.AddToRoleAsync(admin, AppRoles.Admin);
            await userManager.AddToRoleAsync(admin, AppRoles.User);
        }

        await EnsurePlacesAndTemplesAsync(db);
    }

    private static async Task EnsurePlacesAndTemplesAsync(ApplicationDbContext db)
    {
        var catalog = new (string PlaceName, string State, string TempleName, string? Locality, string Description)[]
        {
            ("Varanasi", "Uttar Pradesh", "Kashi Vishwanath", null, "One of the most revered Jyotirlinga shrines."),
            ("Tirupati", "Andhra Pradesh", "Tirupati Balaji", "Tirumala hills", "Sri Venkateswara Temple on Tirumala hills."),
            ("Amritsar", "Punjab", "Golden Temple", null, "Harmandir Sahib, the holiest Gurdwara."),
            ("Madurai", "Tamil Nadu", "Meenakshi Amman", null, "Historic temple dedicated to Goddess Meenakshi."),
            ("Somnath", "Gujarat", "Somnath Temple", null, "First among the twelve Jyotirlinga shrines.")
        };

        foreach (var row in catalog)
        {
            var place = await db.Places.FirstOrDefaultAsync(p =>
                p.Name == row.PlaceName && p.State == row.State);

            if (place is null)
            {
                place = new Place
                {
                    Name = row.PlaceName,
                    State = row.State,
                    Country = "India",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                db.Places.Add(place);
                await db.SaveChangesAsync();
            }

            var temple = await db.Temples.FirstOrDefaultAsync(t => t.Name == row.TempleName);
            if (temple is null)
            {
                db.Temples.Add(new Temple
                {
                    PlaceId = place.Id,
                    Name = row.TempleName,
                    Description = row.Description,
                    Location = AdminCatalogService.BuildLocation(place, row.Locality),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                });
            }
            else if (temple.PlaceId is null)
            {
                temple.PlaceId = place.Id;
                temple.Location = AdminCatalogService.BuildLocation(place, row.Locality);
            }
        }

        await db.SaveChangesAsync();

        // Backfill temples created before Places existed (PlaceId = 0)
        var orphans = await db.Temples
            .Where(t => t.PlaceId == null)
            .ToListAsync();

        foreach (var temple in orphans)
        {
            var place = await db.Places.FirstOrDefaultAsync(p => temple.Location.Contains(p.Name))
                        ?? new Place
                        {
                            Name = temple.Location.Split(',')[0].Trim(),
                            State = temple.Location.Contains(',') ? temple.Location.Split(',')[1].Trim() : null,
                            Country = "India",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        };

            if (place.Id == 0)
            {
                db.Places.Add(place);
                await db.SaveChangesAsync();
            }

            temple.PlaceId = place.Id;
            if (string.IsNullOrWhiteSpace(temple.Location))
                temple.Location = place.DisplayLabel;
        }

        if (orphans.Count > 0)
            await db.SaveChangesAsync();
    }
}
