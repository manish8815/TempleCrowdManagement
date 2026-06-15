namespace TempleCrowdManagement.ViewModels;

public class ChartAnalyticsResponse
{
    public string TimeFrame { get; set; } = string.Empty;
    public IReadOnlyList<ChartDataPoint> Points { get; set; } = Array.Empty<ChartDataPoint>();
}
