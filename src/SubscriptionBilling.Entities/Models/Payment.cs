using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Entities;
public sealed class Payment { public Guid Id {get;set;}=Guid.NewGuid(); public Guid InvoiceId {get;set;} public Invoice? Invoice {get;set;} public decimal Amount {get;set;} public string Currency {get;set;}="INR"; public PaymentStatus Status {get;set;} public string ProviderReference {get;set;}=""; public string IdempotencyKey {get;set;}=""; public DateTime ProcessedUtc {get;set;}=DateTime.UtcNow; }
