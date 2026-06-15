using Microsoft.EntityFrameworkCore;
using TempleCrowdManagement.Data;
using TempleCrowdManagement.Models;
using TempleCrowdManagement.ViewModels;

namespace TempleCrowdManagement.Services;

public class TempleService(ApplicationDbContext db) : ITempleService
{
    public async Task<IReadOnlyList<TempleSearchResult>> SearchAsync(string? query, CancellationToken cancellationToken = default)
    {
        var q = db.Temples.AsNoTracking()
            .Include(t => t.Place)
            .Where(t => t.IsActive);

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim();
            q = q.Where(t => t.Name.Contains(term)
                || t.Location.Contains(term)
                || t.Place.Name.Contains(term)
                || (t.Place.State != null && t.Place.State.Contains(term)));
        }

        return await q
            .OrderBy(t => t.Name)
            .Take(20)
            .Select(t => new TempleSearchResult
            {
                Id = t.Id,
                Name = t.Name,
                Location = t.Location
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Temple?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Temples.AsNoTracking()
            .Include(t => t.Place)
            .FirstOrDefaultAsync(t => t.Id == id && t.IsActive, cancellationToken);
    }
}
