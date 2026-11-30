using Microsoft.AspNetCore.Mvc;
using Snowline.Models;
using Snowline.Services;

namespace Snowline.Controllers;

[AutoValidateAntiforgeryToken]
public sealed class ResortsController(ResortStore store, NwsForecastService forecast) : Controller
{
    public IActionResult Index() => View(store.List());

    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        var resort = store.Find(id);
        if (resort is null)
            return NotFound();

        var hours = await forecast.GetHoursAsync(resort, cancellationToken);
        return View(new ResortOutlook(resort, hours));
    }

    public IActionResult Create() => View("Form", new Resort());

    [HttpPost]
    public IActionResult Create(Resort resort)
    {
        if (!ModelState.IsValid)
            return View("Form", resort);

        store.Add(resort);
        TempData["Status"] = $"Added {resort.Name}.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(Guid id)
    {
        var resort = store.Find(id);
        return resort is null ? NotFound() : View("Form", resort);
    }

    [HttpPost]
    public IActionResult Edit(Guid id, Resort resort)
    {
        resort.Id = id;
        if (!ModelState.IsValid)
            return View("Form", resort);

        if (!store.Update(id, resort))
            return NotFound();

        TempData["Status"] = $"Updated {resort.Name}.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(Guid id)
    {
        var resort = store.Find(id);
        return resort is null ? NotFound() : View(resort);
    }

    [HttpPost, ActionName(nameof(Delete))]
    public IActionResult ConfirmDelete(Guid id)
    {
        if (!store.Delete(id))
            return NotFound();

        TempData["Status"] = "Resort deleted.";
        return RedirectToAction(nameof(Index));
    }
}
