using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Business;
public interface IPaymentGateway { Task<(bool Approved, string Reference)> ChargeAsync(decimal amount, string currency, CancellationToken ct); }
