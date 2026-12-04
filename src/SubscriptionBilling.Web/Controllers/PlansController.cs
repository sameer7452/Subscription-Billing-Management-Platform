using Microsoft.AspNetCore.Mvc;
using SubscriptionBilling.Web.Models;
using SubscriptionBilling.Web.Services;

namespace SubscriptionBilling.Web.Controllers;

public sealed class PlansController(BillingApiClient api) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        try { return View(await api.GetPlansAsync(ct)); }
        catch (HttpRequestException) { TempData["Error"] = "Could not connect to the API. Make sure it is running."; return View(new List<PlanViewModel>()); }
    }

    [HttpGet]
    public IActionResult Create() => View(new CreatePlanViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePlanViewModel model, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(model.Name) || model.Price <= 0 || model.Interval is not (1 or 2))
        {
            ModelState.AddModelError("", "Enter a plan name, a positive price, and a valid billing interval.");
            return View(model);
        }
        try
        {
            await api.CreatePlanAsync(model, ct);
            TempData["Success"] = "Plan created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError("", "The API request failed. Check that the API is running.");
            return View(model);
        }
    }
}
