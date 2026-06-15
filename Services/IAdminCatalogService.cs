using TempleCrowdManagement.Models;
using TempleCrowdManagement.ViewModels.Admin;

namespace TempleCrowdManagement.Services;

public interface IAdminCatalogService
{
    Task<IReadOnlyList<Place>> GetAllPlacesAsync(bool includeInactive = true, CancellationToken cancellationToken = default);
    Task<Place?> GetPlaceByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> SavePlaceAsync(PlaceFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> DeletePlaceAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Temple>> GetAllTemplesAsync(bool includeInactive = true, CancellationToken cancellationToken = default);
    Task<Temple?> GetTempleForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> SaveTempleAsync(TempleFormViewModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string? Error)> DeleteTempleAsync(int id, CancellationToken cancellationToken = default);

    Task<IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> GetPlaceSelectListAsync(int? selectedId = null, CancellationToken cancellationToken = default);
}
