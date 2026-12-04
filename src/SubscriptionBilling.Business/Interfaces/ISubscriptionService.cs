using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Business;
public interface ISubscriptionService { Task<Subscription> CreateAsync(Guid customerId, Guid planId, CancellationToken ct); Task<Subscription> CancelAsync(Guid id, CancellationToken ct); Task<Invoice> RenewAsync(Guid id, CancellationToken ct); }
