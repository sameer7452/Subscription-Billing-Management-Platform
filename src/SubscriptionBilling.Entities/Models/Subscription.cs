using SubscriptionBilling.Entities;

namespace SubscriptionBilling.Entities;

public sealed class Subscription
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public Guid PlanId { get; set; }

    public Plan? Plan { get; set; }

    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

    public DateTime StartUtc { get; set; } = DateTime.UtcNow;

    public DateTime CurrentPeriodStartUtc { get; set; } = DateTime.UtcNow;

    public DateTime CurrentPeriodEndUtc { get; set; }

    public DateTime? CancelledUtc { get; set; }
}