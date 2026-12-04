using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Entities;
public sealed class Customer { public Guid Id {get;set;}=Guid.NewGuid(); public string Name {get;set;}=""; public string Email {get;set;}=""; public DateTime CreatedUtc {get;set;}=DateTime.UtcNow; public bool IsActive {get;set;}=true; public ICollection<Subscription> Subscriptions {get;set;}=new List<Subscription>(); }
