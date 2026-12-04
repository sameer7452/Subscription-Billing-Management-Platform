using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Entities;
public sealed class Plan { public Guid Id {get;set;}=Guid.NewGuid(); public string Name {get;set;}=""; public decimal Price {get;set;} public string Currency {get;set;}="INR"; public BillingInterval Interval {get;set;} public bool IsActive {get;set;}=true; }
