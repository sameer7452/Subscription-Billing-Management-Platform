using Microsoft.AspNetCore.Mvc;
using SubscriptionBilling.Web.Models;
using SubscriptionBilling.Web.Services;

namespace SubscriptionBilling.Web.Controllers;

public sealed class CustomersController(BillingApiClient api) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        try { return View(await api.GetCustomersAsync(ct)); }
        catch (HttpRequestException) { TempData["Error"] = "Could not connect to the API. Make sure it is running."; return View(new List<CustomerViewModel>()); }
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateCustomerViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCustomerViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.Email))
        {
            ModelState.AddModelError("", "Name and email are required.");
            return View(model);
        }
        try
        {
            await api.CreateCustomerAsync(model, ct);
            TempData["Success"] = "Customer created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException)
        {
            ModelState.AddModelError("", "The API request failed. Check that the API is running and the email is not already registered.");
            return View(model);
        }
    }
}
