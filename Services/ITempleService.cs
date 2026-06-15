using TempleCrowdManagement.Models;
using TempleCrowdManagement.ViewModels;

namespace TempleCrowdManagement.Services;

public interface ITempleService
{
    Task<IReadOnlyList<TempleSearchResult>> SearchAsync(string? query, CancellationToken cancellationToken = default);
    Task<Temple?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
