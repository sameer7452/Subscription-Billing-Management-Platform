using Microsoft.AspNetCore.Mvc;
using SubscriptionBilling.Web.Models;
using SubscriptionBilling.Web.Services;

namespace SubscriptionBilling.Web.Controllers;

public sealed class SubscriptionsController(BillingApiClient api) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        try { return View(await api.GetSubscriptionsAsync(ct)); }
        catch (HttpRequestException) { TempData["Error"] = "Could not connect to the API. Make sure it is running."; return View(new List<SubscriptionViewModel>()); }
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var model = new CreateSubscriptionViewModel();
        await LoadOptions(model, ct);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSubscriptionViewModel model, CancellationToken ct)
    {
        if (model.CustomerId == Guid.Empty) ModelState.AddModelError(nameof(model.CustomerId), "Select a customer.");
        if (model.PlanId == Guid.Empty) ModelState.AddModelError(nameof(model.PlanId), "Select a plan.");
        if (!ModelState.IsValid) { await LoadOptions(model, ct); return View(model); }
        try
        {
            await api.CreateSubscriptionAsync(model, ct);
            TempData["Success"] = "Subscription created successfully. An initial invoice has also been generated.";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError(string.Empty, "The API request failed. Check that the API is running and the selected customer and plan exist.");
            await LoadOptions(model, ct);
            return View(model);
        }
    }

    private async Task LoadOptions(CreateSubscriptionViewModel model, CancellationToken ct)
    {
        model.Customers = await api.GetCustomersAsync(ct);
        model.Plans = await api.GetPlansAsync(ct);
    }
}
