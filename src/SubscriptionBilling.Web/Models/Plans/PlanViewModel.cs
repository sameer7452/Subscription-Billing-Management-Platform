namespace SubscriptionBilling.Web.Models;
public sealed class PlanViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Currency { get; set; } = "INR";
    public int Interval { get; set; }
    public bool IsActive { get; set; }
}
