using SubscriptionBilling.Entities;

namespace SubscriptionBilling.Business;

public sealed class PaymentService(
    IBillingRepository repo,
    IPaymentGateway gateway) : IPaymentService
{
    public async Task<Payment> PayAsync(Guid invoiceId, string key, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Idempotency key is required.", nameof(key));

        var existingPayment = await repo.GetPaymentByKeyAsync(key, ct);
        if (existingPayment is not null)
        {
            if (existingPayment.InvoiceId != invoiceId)
                throw new InvalidOperationException(
                    "This idempotency key has already been used for a different invoice.");

            return existingPayment;
        }

        var invoice = await repo.GetInvoiceAsync(invoiceId, ct)
            ?? throw new KeyNotFoundException("Invoice not found.");

        if (invoice.Status != InvoiceStatus.Pending)
            throw new InvalidOperationException("Only pending invoices can be paid.");

        var charge = await gateway.ChargeAsync(invoice.Amount, invoice.Currency, ct);
        var payment = new Payment
        {
            InvoiceId = invoice.Id,
            Amount = invoice.Amount,
            Currency = invoice.Currency,
            Status = charge.Approved ? PaymentStatus.Succeeded : PaymentStatus.Failed,
            ProviderReference = charge.Reference,
            IdempotencyKey = key,
            ProcessedUtc = DateTime.UtcNow
        };

        if (charge.Approved)
        {
            invoice.Status = InvoiceStatus.Paid;

            if (invoice.IsRenewal && invoice.Subscription is not null)
            {
                var subscription = invoice.Subscription;
                if (subscription.Status == SubscriptionStatus.PastDue && subscription.Plan is not null)
                {
                    subscription.CurrentPeriodStartUtc = subscription.CurrentPeriodEndUtc;
                    subscription.CurrentPeriodEndUtc =
                        subscription.Plan.Interval == BillingInterval.Monthly
                            ? subscription.CurrentPeriodEndUtc.AddMonths(1)
                            : subscription.CurrentPeriodEndUtc.AddYears(1);
                    subscription.Status = SubscriptionStatus.Active;
                    subscription.CancelledUtc = null;
                }
            }
        }

        // Failed payments are recorded, but leave the invoice Pending and
        // the subscription PastDue so the admin can retry before the due date.
        await repo.AddPaymentAsync(payment, ct);
        await repo.SaveChangesAsync(ct);
        return payment;
    }
}
