using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TempleCrowdManagement.Services;

namespace TempleCrowdManagement.Controllers.Api;

[ApiController]
[Route("api/crowd")]
[EnableRateLimiting("public-api")]
public class CrowdApiController(ICrowdAnalyticsService analytics) : ControllerBase
{
    [HttpGet("{templeId:int}/headcount")]
    public async Task<IActionResult> GetHeadcount(int templeId, [FromQuery] string date, CancellationToken cancellationToken)
    {
        if (!DateOnly.TryParse(date, out var visitDate))
            return BadRequest(new { error = "Invalid date format. Use yyyy-MM-dd." });

        var result = await analytics.GetPublicHeadcountAsync(templeId, visitDate, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{templeId:int}/chart")]
    public async Task<IActionResult> GetChart(int templeId, [FromQuery] string timeFrame = "1M", CancellationToken cancellationToken = default)
    {
        var allowed = new[] { "1M", "3M", "6M", "1Y" };
        if (!allowed.Contains(timeFrame.ToUpperInvariant()))
            return BadRequest(new { error = "timeFrame must be 1M, 3M, 6M, or 1Y." });

        var result = await analytics.GetChartDataAsync(templeId, timeFrame, cancellationToken);
        return Ok(result);
    }
}
