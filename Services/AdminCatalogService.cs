using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TempleCrowdManagement.Data;
using TempleCrowdManagement.Models;
using TempleCrowdManagement.ViewModels.Admin;

namespace TempleCrowdManagement.Services;

public class AdminCatalogService(ApplicationDbContext db) : IAdminCatalogService
{
    public async Task<IReadOnlyList<Place>> GetAllPlacesAsync(bool includeInactive = true, CancellationToken cancellationToken = default)
    {
        var q = db.Places.AsNoTracking().Include(p => p.Temples).AsQueryable();
        if (!includeInactive)
            q = q.Where(p => p.IsActive);
        return await q.OrderBy(p => p.Name).ToListAsync(cancellationToken);
    }

    public async Task<Place?> GetPlaceByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Places.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<(bool Success, string? Error)> SavePlaceAsync(PlaceFormViewModel model, CancellationToken cancellationToken = default)
    {
        Place place;
        if (model.Id == 0)
        {
            place = new Place { CreatedAt = DateTime.UtcNow };
            db.Places.Add(place);
        }
        else
        {
            place = await db.Places.FirstOrDefaultAsync(p => p.Id == model.Id, cancellationToken)
                    ?? throw new InvalidOperationException("Place not found.");
        }

        place.Name = model.Name.Trim();
        place.State = string.IsNullOrWhiteSpace(model.State) ? null : model.State.Trim();
        place.Country = model.Country.Trim();
        place.IsActive = model.IsActive;

        await db.SaveChangesAsync(cancellationToken);
        await RefreshTempleLocationsForPlaceAsync(place.Id, cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeletePlaceAsync(int id, CancellationToken cancellationToken = default)
    {
        var hasTemples = await db.Temples.AnyAsync(t => t.PlaceId == id, cancellationToken);
        if (hasTemples)
            return (false, "Cannot delete a place that still has temples. Deactivate it or reassign temples first.");

        var place = await db.Places.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (place is null)
            return (false, "Place not found.");

        db.Places.Remove(place);
        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<IReadOnlyList<Temple>> GetAllTemplesAsync(bool includeInactive = true, CancellationToken cancellationToken = default)
    {
        var q = db.Temples.AsNoTracking().Include(t => t.Place).AsQueryable();
        if (!includeInactive)
            q = q.Where(t => t.IsActive);
        return await q.OrderBy(t => t.Name).ToListAsync(cancellationToken);
    }

    public async Task<Temple?> GetTempleForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Temples.Include(t => t.Place).FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<(bool Success, string? Error)> SaveTempleAsync(TempleFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (model.PlaceId < 1)
            return (false, "Please select a place.");

        var place = await db.Places.FirstOrDefaultAsync(p => p.Id == model.PlaceId, cancellationToken);
        if (place is null)
            return (false, "Selected place does not exist.");

        Temple temple;
        if (model.Id == 0)
        {
            temple = new Temple { CreatedAt = DateTime.UtcNow };
            db.Temples.Add(temple);
        }
        else
        {
            temple = await db.Temples.FirstOrDefaultAsync(t => t.Id == model.Id, cancellationToken)
                     ?? throw new InvalidOperationException("Temple not found.");
        }

        temple.PlaceId = model.PlaceId;
        temple.Name = model.Name.Trim();
        temple.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        temple.IsActive = model.IsActive;
        temple.Location = BuildLocation(place, model.Locality);

        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteTempleAsync(int id, CancellationToken cancellationToken = default)
    {
        var hasBookings = await db.VisitBookings.AnyAsync(v => v.TempleId == id, cancellationToken);
        if (hasBookings)
            return (false, "Cannot delete a temple with visit bookings. Deactivate it instead.");

        var temple = await db.Temples.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (temple is null)
            return (false, "Temple not found.");

        db.Temples.Remove(temple);
        await db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<IEnumerable<SelectListItem>> GetPlaceSelectListAsync(int? selectedId = null, CancellationToken cancellationToken = default)
    {
        var places = await db.Places.AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

        return places.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.DisplayLabel,
            Selected = selectedId == p.Id
        });
    }

    private async Task RefreshTempleLocationsForPlaceAsync(int placeId, CancellationToken cancellationToken)
    {
        var place = await db.Places.AsNoTracking().FirstAsync(p => p.Id == placeId, cancellationToken);
        var temples = await db.Temples.Where(t => t.PlaceId == placeId).ToListAsync(cancellationToken);
        foreach (var temple in temples)
        {
            var locality = ExtractLocality(temple.Location, place.DisplayLabel);
            temple.Location = BuildLocation(place, locality);
        }
        if (temples.Count > 0)
            await db.SaveChangesAsync(cancellationToken);
    }

    internal static string BuildLocation(Place place, string? locality)
    {
        var baseLabel = place.DisplayLabel;
        if (string.IsNullOrWhiteSpace(locality))
            return baseLabel;
        return $"{locality.Trim()}, {baseLabel}";
    }

    internal static string? ExtractLocality(string location, string placeDisplayLabel)
    {
        if (location.EndsWith(placeDisplayLabel, StringComparison.OrdinalIgnoreCase))
        {
            var prefix = location[..^placeDisplayLabel.Length].TrimEnd(',', ' ');
            return string.IsNullOrWhiteSpace(prefix) ? null : prefix;
        }
        return null;
    }
}
