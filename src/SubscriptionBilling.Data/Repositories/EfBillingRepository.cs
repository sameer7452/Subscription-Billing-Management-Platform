using Microsoft.EntityFrameworkCore;
using SubscriptionBilling.Business;
using SubscriptionBilling.Entities;

namespace SubscriptionBilling.Data;

public sealed class EfBillingRepository(BillingDbContext db)
    : ICustomerRepository, IPlanRepository, IBillingRepository
{
    public Task<Customer?> GetCustomerAsync(Guid id, CancellationToken ct) =>
        db.Customers.FindAsync(new object[] { id }, ct).AsTask();

    public Task<List<Customer>> GetCustomersAsync(CancellationToken ct) =>
        db.Customers.OrderBy(x => x.Name).ToListAsync(ct);

    public async Task AddCustomerAsync(Customer customer, CancellationToken ct) =>
        await db.Customers.AddAsync(customer, ct);

    public Task<Plan?> GetPlanAsync(Guid id, CancellationToken ct) =>
        db.Plans.FindAsync(new object[] { id }, ct).AsTask();

    public Task<List<Plan>> GetPlansAsync(CancellationToken ct) =>
        db.Plans.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(ct);

    public async Task AddPlanAsync(Plan plan, CancellationToken ct) =>
        await db.Plans.AddAsync(plan, ct);

    public Task<Subscription?> GetSubscriptionAsync(Guid id, CancellationToken ct) =>
        db.Subscriptions
            .Include(x => x.Plan)
            .Include(x => x.Customer)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Subscription>> GetSubscriptionsAsync(CancellationToken ct) =>
        db.Subscriptions
            .Include(x => x.Plan)
            .Include(x => x.Customer)
            .OrderByDescending(x => x.StartUtc)
            .ToListAsync(ct);

    public async Task<List<Guid>> GetDueSubscriptionIdsAsync(DateTime now, CancellationToken ct)
    {
        var pendingInvoiceSubscriptionIds = await db.Invoices
            .Where(x => x.Status == InvoiceStatus.Pending)
            .Select(x => x.SubscriptionId)
            .Distinct()
            .ToListAsync(ct);

        return await db.Subscriptions
            .Where(x => x.Status == SubscriptionStatus.Active && x.CurrentPeriodEndUtc <= now)
            .Where(x => !pendingInvoiceSubscriptionIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task AddSubscriptionAsync(Subscription subscription, CancellationToken ct) =>
        await db.Subscriptions.AddAsync(subscription, ct);

    public async Task AddInvoiceAsync(Invoice invoice, CancellationToken ct) =>
        await db.Invoices.AddAsync(invoice, ct);

    public Task<Invoice?> GetInvoiceAsync(Guid id, CancellationToken ct) =>
        db.Invoices
            .Include(x => x.Subscription)
                .ThenInclude(x => x!.Plan)
            .Include(x => x.Subscription)
                .ThenInclude(x => x!.Customer)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Invoice>> GetInvoicesAsync(CancellationToken ct) =>
        db.Invoices
            .Include(x => x.Subscription)
                .ThenInclude(x => x!.Customer)
            .OrderByDescending(x => x.IssuedUtc)
            .ToListAsync(ct);

    public Task<List<Payment>> GetPaymentsAsync(CancellationToken ct) =>
        db.Payments
            .Include(x => x.Invoice)
            .OrderByDescending(x => x.ProcessedUtc)
            .ToListAsync(ct);

    public Task<Payment?> GetPaymentByKeyAsync(string key, CancellationToken ct) =>
        db.Payments.FirstOrDefaultAsync(x => x.IdempotencyKey == key, ct);

    public async Task AddPaymentAsync(Payment payment, CancellationToken ct) =>
        await db.Payments.AddAsync(payment, ct);

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
