using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TempleCrowdManagement.Constants;
using TempleCrowdManagement.Services;
using TempleCrowdManagement.ViewModels.Admin;

namespace TempleCrowdManagement.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
public class PlacesController(IAdminCatalogService catalog) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var places = await catalog.GetAllPlacesAsync(cancellationToken: cancellationToken);
        return View(places);
    }

    public IActionResult Create() => View("Edit", new PlaceFormViewModel());

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var place = await catalog.GetPlaceByIdAsync(id, cancellationToken);
        if (place is null) return NotFound();

        return View(new PlaceFormViewModel
        {
            Id = place.Id,
            Name = place.Name,
            State = place.State,
            Country = place.Country,
            IsActive = place.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(PlaceFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View("Edit", model);

        var (success, error) = await catalog.SavePlaceAsync(model, cancellationToken);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View("Edit", model);
        }

        TempData["Success"] = model.Id == 0 ? "Place added successfully." : "Place updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var (success, error) = await catalog.DeletePlaceAsync(id, cancellationToken);
        TempData[success ? "Success" : "Error"] = success ? "Place deleted." : error;
        return RedirectToAction(nameof(Index));
    }
}
