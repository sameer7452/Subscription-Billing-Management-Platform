using Microsoft.AspNetCore.Mvc;
using SubscriptionBilling.Web.Models;
using SubscriptionBilling.Web.Services;

namespace SubscriptionBilling.Web.Controllers;

public sealed class HomeController(BillingApiClient api, ILogger<HomeController> logger) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        try
        {
            var customers = await api.GetCustomersAsync(ct);
            var plans = await api.GetPlansAsync(ct);
            return View(new DashboardViewModel
            {
                CustomerCount = customers.Count,
                PlanCount = plans.Count,
                RecentCustomers = customers.OrderByDescending(x => x.CreatedUtc).Take(5).ToList(),
                Plans = plans.Take(4).ToList()
            });
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Could not reach the Billing API.");
            ViewBag.ApiUnavailable = "The API could not be reached. Start SubscriptionBilling.API and verify ApiSettings:BaseUrl.";
            return View(new DashboardViewModel());
        }
    }
}
