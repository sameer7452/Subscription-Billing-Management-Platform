namespace SubscriptionBilling.Web.Models;

public class DashboardViewModel
{
    public int CustomerCount { get; set; }

    public int PlanCount { get; set; }

    public List<CustomerViewModel> RecentCustomers { get; set; } = new();

    public List<PlanViewModel> Plans { get; set; } = new();
}