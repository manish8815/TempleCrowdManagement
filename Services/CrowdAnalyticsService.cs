using Microsoft.EntityFrameworkCore;
using TempleCrowdManagement.Data;
using TempleCrowdManagement.ViewModels;

namespace TempleCrowdManagement.Services;

public class CrowdAnalyticsService(ApplicationDbContext db) : ICrowdAnalyticsService
{
    public async Task<int> GetTotalHeadcountAsync(int templeId, DateOnly visitDate, CancellationToken cancellationToken = default)
    {
        return await db.VisitBookings
            .AsNoTracking()
            .Where(v => v.TempleId == templeId && v.VisitDate == visitDate)
            .SumAsync(v => v.HeadCount, cancellationToken);
    }

    public async Task<CrowdHeadcountResponse> GetPublicHeadcountAsync(int templeId, DateOnly visitDate, CancellationToken cancellationToken = default)
    {
        var total = await GetTotalHeadcountAsync(templeId, visitDate, cancellationToken);
        return PrivacyHelper.ToHeadcountResponse(total);
    }

    public async Task<ChartAnalyticsResponse> GetChartDataAsync(int templeId, string timeFrame, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var (startDate, granularity) = ResolveTimeFrame(timeFrame, today);

        var bookings = await db.VisitBookings
            .AsNoTracking()
            .Where(v => v.TempleId == templeId && v.VisitDate >= startDate && v.VisitDate < today)
            .GroupBy(v => v.VisitDate)
            .Select(g => new { g.Key, Total = g.Sum(x => x.HeadCount) })
            .ToListAsync(cancellationToken);

        var dailyTotals = bookings.ToDictionary(b => b.Key, b => b.Total);
        var points = BuildBuckets(startDate, today.AddDays(-1), granularity, dailyTotals);

        return new ChartAnalyticsResponse
        {
            TimeFrame = timeFrame.ToUpperInvariant(),
            Points = points
        };
    }

    private static (DateOnly Start, ChartGranularity Granularity) ResolveTimeFrame(string timeFrame, DateOnly today)
    {
        return timeFrame.ToUpperInvariant() switch
        {
            "1M" => (today.AddMonths(-1), ChartGranularity.Daily),
            "3M" => (today.AddMonths(-3), ChartGranularity.Weekly),
            "6M" => (today.AddMonths(-6), ChartGranularity.Weekly),
            "1Y" => (today.AddYears(-1), ChartGranularity.Monthly),
            _ => (today.AddMonths(-1), ChartGranularity.Daily)
        };
    }

    private static List<ChartDataPoint> BuildBuckets(
        DateOnly start,
        DateOnly end,
        ChartGranularity granularity,
        Dictionary<DateOnly, int> dailyTotals)
    {
        var points = new List<ChartDataPoint>();

        switch (granularity)
        {
            case ChartGranularity.Daily:
                for (var d = start; d <= end; d = d.AddDays(1))
                {
                    dailyTotals.TryGetValue(d, out var total);
                    points.Add(CreatePoint(d.ToString("MMM d"), total));
                }
                break;

            case ChartGranularity.Weekly:
                for (var weekStart = start; weekStart <= end; weekStart = weekStart.AddDays(7))
                {
                    var weekEnd = weekStart.AddDays(6);
                    if (weekEnd > end) weekEnd = end;
                    var total = SumRange(dailyTotals, weekStart, weekEnd);
                    points.Add(CreatePoint($"{weekStart:MMM d} – {weekEnd:MMM d}", total));
                }
                break;

            case ChartGranularity.Monthly:
                var cursor = new DateOnly(start.Year, start.Month, 1);
                while (cursor <= end)
                {
                    var monthEnd = new DateOnly(cursor.Year, cursor.Month, DateTime.DaysInMonth(cursor.Year, cursor.Month));
                    if (monthEnd > end) monthEnd = end;
                    var total = SumRange(dailyTotals, cursor, monthEnd);
                    points.Add(CreatePoint(cursor.ToString("MMM yyyy"), total));
                    cursor = cursor.AddMonths(1);
                }
                break;
        }

        return points;
    }

    private static int SumRange(Dictionary<DateOnly, int> dailyTotals, DateOnly from, DateOnly to)
    {
        var sum = 0;
        for (var d = from; d <= to; d = d.AddDays(1))
        {
            if (dailyTotals.TryGetValue(d, out var dayTotal))
                sum += dayTotal;
        }
        return sum;
    }

    private static ChartDataPoint CreatePoint(string label, int rawTotal)
    {
        var masked = rawTotal < Constants.PrivacyConstants.DisclosureThreshold;
        return new ChartDataPoint
        {
            Label = label,
            DisplayValue = PrivacyHelper.MaskForChart(rawTotal),
            IsMasked = masked
        };
    }

    private enum ChartGranularity { Daily, Weekly, Monthly }
}
