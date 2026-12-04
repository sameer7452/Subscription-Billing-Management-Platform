namespace SubscriptionBilling.Web.Models;

public sealed class SubscriptionViewModel
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public Guid PlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public decimal PlanPrice { get; set; }
    public string PlanCurrency { get; set; } = "INR";
    public string Status { get; set; } = string.Empty;
    public DateTime StartUtc { get; set; }
    public DateTime CurrentPeriodStartUtc { get; set; }
    public DateTime CurrentPeriodEndUtc { get; set; }
    public DateTime? CancelledUtc { get; set; }
}
