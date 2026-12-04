namespace SubscriptionBilling.Web.Models;
public sealed class CreateSubscriptionViewModel
{
    public Guid CustomerId { get; set; }
    public Guid PlanId { get; set; }
    public List<CustomerViewModel> Customers { get; set; } = [];
    public List<PlanViewModel> Plans { get; set; } = [];
}
