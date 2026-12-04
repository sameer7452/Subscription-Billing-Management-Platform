namespace SubscriptionBilling.Web.Models;
public sealed class CreatePlanViewModel
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Currency { get; set; } = "INR";
    public int Interval { get; set; } = 1;
}
