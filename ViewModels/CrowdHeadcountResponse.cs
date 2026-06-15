namespace TempleCrowdManagement.ViewModels;

public class CrowdHeadcountResponse
{
    public string DisplayMessage { get; set; } = string.Empty;
    public bool HighTraffic { get; set; }
    public bool ShowExactCount { get; set; }
    public int? ExactCount { get; set; }
}
