using SubscriptionBilling.Business;
using SubscriptionBilling.Entities;

namespace SubscriptionBilling.Tests;

internal static class TestData
{
    public static Subscription CreateSubscription(SubscriptionStatus status, DateTime periodEnd)
    {
        var plan = new Plan
        {
            Name = "Test plan",
            Price = 549m,
            Currency = "INR",
            Interval = BillingInterval.Monthly,
            IsActive = true
        };

        return new Subscription
        {
            Id = Guid.NewGuid(),
            PlanId = plan.Id,
            Plan = plan,
            CustomerId = Guid.NewGuid(),
            Status = status,
            CurrentPeriodStartUtc = periodEnd.AddMonths(-1),
            CurrentPeriodEndUtc = periodEnd
        };
    }

    public static Invoice CreateInvoice(Subscription subscription, bool isRenewal) =>
        new()
        {
            Id = Guid.NewGuid(),
            SubscriptionId = subscription.Id,
            Subscription = subscription,
            Amount = subscription.Plan!.Price,
            Currency = subscription.Plan.Currency,
            Status = InvoiceStatus.Pending,
            IsRenewal = isRenewal
        };
}

internal sealed class FakeBillingRepository : IBillingRepository
{
    public Subscription? Subscription { get; set; }
    public Invoice? Invoice { get; set; }
    public Payment? ExistingPayment { get; set; }
    public Invoice? AddedInvoice { get; private set; }
    public Payment? AddedPayment { get; private set; }
    public int SaveChangesCalls { get; private set; }
    public int AddPaymentCalls { get; private set; }

    public Task<Subscription?> GetSubscriptionAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Subscription?.Id == id ? Subscription : null);

    public Task<List<Subscription>> GetSubscriptionsAsync(CancellationToken ct) =>
        Task.FromResult(Subscription is null ? new List<Subscription>() : new List<Subscription> { Subscription });

    public Task<List<Guid>> GetDueSubscriptionIdsAsync(DateTime now, CancellationToken ct) =>
        Task.FromResult(new List<Guid>());

    public Task AddSubscriptionAsync(Subscription item, CancellationToken ct) => Task.CompletedTask;

    public Task AddInvoiceAsync(Invoice invoice, CancellationToken ct)
    {
        AddedInvoice = invoice;
        return Task.CompletedTask;
    }

    public Task<Invoice?> GetInvoiceAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Invoice?.Id == id ? Invoice : null);

    public Task<List<Invoice>> GetInvoicesAsync(CancellationToken ct) =>
        Task.FromResult(Invoice is null ? new List<Invoice>() : new List<Invoice> { Invoice });

    public Task<List<Payment>> GetPaymentsAsync(CancellationToken ct) =>
        Task.FromResult(new List<Payment>());

    public Task<Payment?> GetPaymentByKeyAsync(string key, CancellationToken ct) =>
        Task.FromResult(ExistingPayment?.IdempotencyKey == key ? ExistingPayment : null);

    public Task AddPaymentAsync(Payment payment, CancellationToken ct)
    {
        AddedPayment = payment;
        AddPaymentCalls++;
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        SaveChangesCalls++;
        return Task.CompletedTask;
    }
}

internal sealed class FakePaymentGateway(bool approved) : IPaymentGateway
{
    public int CallCount { get; private set; }

    public Task<(bool Approved, string Reference)> ChargeAsync(
        decimal amount, string currency, CancellationToken ct)
    {
        CallCount++;
        return Task.FromResult((approved, "TEST-REFERENCE"));
    }
}

internal sealed class FakeCustomers : ICustomerRepository
{
    public Task<Customer?> GetCustomerAsync(Guid id, CancellationToken ct) =>
        Task.FromResult<Customer?>(null);

    public Task<List<Customer>> GetCustomersAsync(CancellationToken ct) =>
        Task.FromResult(new List<Customer>());

    public Task AddCustomerAsync(Customer customer, CancellationToken ct) =>
        Task.CompletedTask;
        
    public Task SaveChangesAsync(CancellationToken ct) =>
    Task.CompletedTask;
}

internal sealed class FakePlans : IPlanRepository
{
    public Task<Plan?> GetPlanAsync(Guid id, CancellationToken ct) =>
        Task.FromResult<Plan?>(null);

    public Task<List<Plan>> GetPlansAsync(CancellationToken ct) =>
        Task.FromResult(new List<Plan>());

    public Task AddPlanAsync(Plan plan, CancellationToken ct) =>
        Task.CompletedTask;
        
    public Task SaveChangesAsync(CancellationToken ct) =>
    Task.CompletedTask;
}
