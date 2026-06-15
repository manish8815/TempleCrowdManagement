using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TempleCrowdManagement.Constants;
using TempleCrowdManagement.Services;
using TempleCrowdManagement.ViewModels.Admin;

namespace TempleCrowdManagement.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
public class TemplesController(IAdminCatalogService catalog) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var temples = await catalog.GetAllTemplesAsync(cancellationToken: cancellationToken);
        return View(temples);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new TempleFormViewModel
        {
            Places = await catalog.GetPlaceSelectListAsync(cancellationToken: cancellationToken)
        };
        return View("Edit", model);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var temple = await catalog.GetTempleForEditAsync(id, cancellationToken);
        if (temple is null) return NotFound();

        var model = new TempleFormViewModel
        {
            Id = temple.Id,
            PlaceId = temple.PlaceId ?? 0,
            Name = temple.Name,
            Locality = temple.Place is not null
                ? AdminCatalogService.ExtractLocality(temple.Location, temple.Place.DisplayLabel)
                : null,
            Description = temple.Description,
            IsActive = temple.IsActive,
            Places = await catalog.GetPlaceSelectListAsync(temple.PlaceId, cancellationToken)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(TempleFormViewModel model, CancellationToken cancellationToken)
    {
        model.Places = await catalog.GetPlaceSelectListAsync(model.PlaceId, cancellationToken);

        if (!ModelState.IsValid)
            return View("Edit", model);

        var (success, error) = await catalog.SaveTempleAsync(model, cancellationToken);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View("Edit", model);
        }

        TempData["Success"] = model.Id == 0 ? "Temple added successfully." : "Temple updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var (success, error) = await catalog.DeleteTempleAsync(id, cancellationToken);
        TempData[success ? "Success" : "Error"] = success ? "Temple deleted." : error;
        return RedirectToAction(nameof(Index));
    }
}
