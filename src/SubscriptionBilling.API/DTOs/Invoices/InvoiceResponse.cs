namespace SubscriptionBilling.API.DTOs.Invoices;

public sealed record InvoiceResponse(Guid Id, Guid SubscriptionId, string InvoiceNumber, decimal Amount, string Currency, int Status, DateTime IssuedUtc, DateTime DueUtc);
