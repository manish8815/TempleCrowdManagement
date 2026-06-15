namespace TempleCrowdManagement.Constants;

public static class PrivacyConstants
{
    /// <summary>Raw totals below this value are never exposed to the public.</summary>
    public const int DisclosureThreshold = 50;

    /// <summary>Maximum headcount a single user may register per submission.</summary>
    public const int MaxHeadCountPerSubmission = 50;

    /// <summary>Flattened chart value for sub-threshold aggregates (prevents reverse-engineering).</summary>
    public const int ChartMaskValue = 25;
}
