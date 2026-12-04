using SubscriptionBilling.Business;
namespace SubscriptionBilling.Data;
public sealed class SimulatedPaymentGateway:IPaymentGateway {
 public Task<(bool Approved,string Reference)> ChargeAsync(decimal amount,string currency,CancellationToken ct)=>Task.FromResult((amount>0,$"SIM-{Guid.NewGuid():N}"));
}
