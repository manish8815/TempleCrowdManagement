using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TempleCrowdManagement.Services;
using TempleCrowdManagement.ViewModels;

namespace TempleCrowdManagement.Controllers;

public class TemplesController(
    ITempleService templeService,
    IVisitBookingService bookingService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Search(string? q, CancellationToken cancellationToken)
    {
        var results = await templeService.SearchAsync(q, cancellationToken);
        return Json(results);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, DateOnly? date, CancellationToken cancellationToken)
    {
        var temple = await templeService.GetByIdAsync(id, cancellationToken);
        if (temple is null)
            return NotFound();

        var selectedDate = date ?? DateOnly.FromDateTime(DateTime.Today);
        var model = new TempleDetailsViewModel
        {
            Id = temple.Id,
            Name = temple.Name,
            Location = temple.Location,
            Description = temple.Description,
            SelectedDate = selectedDate,
            ReturnUrl = Url.Action(nameof(Details), new { id, date = selectedDate.ToString("yyyy-MM-dd") })
        };

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var existing = await bookingService.GetUserBookingAsync(userId, id, selectedDate, cancellationToken);
            if (existing is not null)
            {
                model.UserBooking = new VisitBookingStatusViewModel
                {
                    HasExistingBooking = true,
                    BookingId = existing.Id,
                    HeadCount = existing.HeadCount,
                    VisitDate = existing.VisitDate
                };
            }
        }

        return View(model);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> MyBooking(int templeId, DateOnly date, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var existing = await bookingService.GetUserBookingAsync(userId, templeId, date, cancellationToken);

        if (existing is null)
            return Json(new { hasExistingBooking = false });

        return Json(new
        {
            hasExistingBooking = true,
            bookingId = existing.Id,
            headCount = existing.HeadCount,
            visitDate = existing.VisitDate.ToString("yyyy-MM-dd")
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveBooking([FromForm] VisitBookingFormModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (success, error, booking) = await bookingService.UpsertBookingAsync(userId, model, cancellationToken);

        if (!success)
            return BadRequest(new { error });

        return Json(new
        {
            success = true,
            bookingId = booking!.Id,
            headCount = booking.HeadCount,
            visitDate = booking.VisitDate.ToString("yyyy-MM-dd"),
            isUpdate = booking.UpdatedAt.HasValue
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelBooking([FromForm] int bookingId, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (success, error) = await bookingService.CancelBookingAsync(userId, bookingId, cancellationToken);

        if (!success)
            return BadRequest(new { error });

        return Json(new { success = true });
    }
}
