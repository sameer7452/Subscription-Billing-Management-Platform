namespace SubscriptionBilling.Entities;

public sealed class Invoice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SubscriptionId { get; set; }
    public Subscription? Subscription { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "INR";
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;
    public DateTime IssuedUtc { get; set; } = DateTime.UtcNow;
    public DateTime DueUtc { get; set; } = DateTime.UtcNow.AddDays(7);

    // Initial invoices do not change the subscription period when paid.
    // Renewal invoices advance the period only after successful payment.
    public bool IsRenewal { get; set; }
}
