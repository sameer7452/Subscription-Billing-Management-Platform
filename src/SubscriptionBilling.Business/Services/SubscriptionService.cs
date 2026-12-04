using SubscriptionBilling.Entities;

namespace SubscriptionBilling.Business;

public sealed class SubscriptionService(
    ICustomerRepository customers,
    IPlanRepository plans,
    IBillingRepository billing) : ISubscriptionService
{
    public async Task<Subscription> CreateAsync(Guid customerId, Guid planId, CancellationToken ct)
    {
        var customer = await customers.GetCustomerAsync(customerId, ct)
            ?? throw new KeyNotFoundException("Customer not found.");
        var plan = await plans.GetPlanAsync(planId, ct)
            ?? throw new KeyNotFoundException("Plan not found.");

        if (!plan.IsActive)
            throw new InvalidOperationException("Plan is inactive.");

        var now = DateTime.UtcNow;
        var periodEnd = GetNextPeriod(now, plan.Interval);

        var subscription = new Subscription
        {
            CustomerId = customerId,
            Customer = customer,
            PlanId = planId,
            Plan = plan,
            StartUtc = now,
            CurrentPeriodStartUtc = now,
            CurrentPeriodEndUtc = periodEnd,
            Status = SubscriptionStatus.Active
        };

        await billing.AddSubscriptionAsync(subscription, ct);
        await billing.AddInvoiceAsync(new Invoice
        {
            SubscriptionId = subscription.Id,
            InvoiceNumber = CreateInvoiceNumber(),
            Amount = plan.Price,
            Currency = plan.Currency,
            IssuedUtc = now,
            DueUtc = now.AddDays(7),
            IsRenewal = false
        }, ct);

        await billing.SaveChangesAsync(ct);
        return subscription;
    }

    public async Task<Subscription> CancelAsync(Guid id, CancellationToken ct)
    {
        var subscription = await billing.GetSubscriptionAsync(id, ct)
            ?? throw new KeyNotFoundException("Subscription not found.");

        if (subscription.Status != SubscriptionStatus.Cancelled)
        {
            subscription.Status = SubscriptionStatus.Cancelled;
            subscription.CancelledUtc = DateTime.UtcNow;
            await billing.SaveChangesAsync(ct);
        }

        return subscription;
    }

    public async Task<Invoice> RenewAsync(Guid id, CancellationToken ct)
    {
        var subscription = await billing.GetSubscriptionAsync(id, ct)
            ?? throw new KeyNotFoundException("Subscription not found.");

        if (subscription.Status != SubscriptionStatus.Active || subscription.Plan is null)
            throw new InvalidOperationException("Subscription cannot be renewed.");

        var now = DateTime.UtcNow;
        if (subscription.CurrentPeriodEndUtc > now)
            throw new InvalidOperationException("Subscription is not due for renewal.");

        var invoice = new Invoice
        {
            SubscriptionId = subscription.Id,
            InvoiceNumber = CreateInvoiceNumber(),
            Amount = subscription.Plan.Price,
            Currency = subscription.Plan.Currency,
            IssuedUtc = now,
            DueUtc = now.AddDays(7),
            IsRenewal = true,
            Status = InvoiceStatus.Pending
        };

        // Do not advance the billing period until the renewal invoice is paid.
        subscription.Status = SubscriptionStatus.PastDue;
        await billing.AddInvoiceAsync(invoice, ct);
        await billing.SaveChangesAsync(ct);

        return invoice;
    }

    private static DateTime GetNextPeriod(DateTime start, BillingInterval interval) =>
        interval == BillingInterval.Monthly ? start.AddMonths(1) : start.AddYears(1);

    private static string CreateInvoiceNumber() => $"INV-{Guid.NewGuid():N}".ToUpperInvariant();
}
