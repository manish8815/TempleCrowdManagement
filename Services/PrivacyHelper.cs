using TempleCrowdManagement.Constants;
using TempleCrowdManagement.ViewModels;

namespace TempleCrowdManagement.Services;

public static class PrivacyHelper
{
    public static CrowdHeadcountResponse ToHeadcountResponse(int totalHeadCount)
    {
        if (totalHeadCount < PrivacyConstants.DisclosureThreshold)
        {
            return new CrowdHeadcountResponse
            {
                DisplayMessage = "🟢 Less than 50 people are visiting",
                HighTraffic = false,
                ShowExactCount = false
            };
        }

        return new CrowdHeadcountResponse
        {
            DisplayMessage = $"🔴 {totalHeadCount} people are visiting",
            HighTraffic = true,
            ShowExactCount = true,
            ExactCount = totalHeadCount
        };
    }

    public static int MaskForChart(int aggregateHeadCount) =>
        aggregateHeadCount < PrivacyConstants.DisclosureThreshold
            ? PrivacyConstants.ChartMaskValue
            : aggregateHeadCount;
}
