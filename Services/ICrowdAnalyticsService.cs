using TempleCrowdManagement.ViewModels;

namespace TempleCrowdManagement.Services;

public interface ICrowdAnalyticsService
{
    Task<int> GetTotalHeadcountAsync(int templeId, DateOnly visitDate, CancellationToken cancellationToken = default);
    Task<CrowdHeadcountResponse> GetPublicHeadcountAsync(int templeId, DateOnly visitDate, CancellationToken cancellationToken = default);
    Task<ChartAnalyticsResponse> GetChartDataAsync(int templeId, string timeFrame, CancellationToken cancellationToken = default);
}
