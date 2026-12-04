using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Business;
public interface IPaymentService { Task<Payment> PayAsync(Guid invoiceId, string key, CancellationToken ct); }
