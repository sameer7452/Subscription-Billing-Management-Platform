namespace SubscriptionBilling.API.DTOs.Payments;

public sealed record PaymentResponse(Guid Id, Guid InvoiceId, decimal Amount, string Currency, int Status, string ProviderReference, DateTime ProcessedUtc);
