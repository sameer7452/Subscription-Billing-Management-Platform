using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Business;
public sealed class PlanService(IPlanRepository repo) {
 public async Task<Plan> CreateAsync(string name,decimal price,string currency,BillingInterval interval,CancellationToken ct) { if(string.IsNullOrWhiteSpace(name)||price<=0) throw new ArgumentException("Plan name and positive price are required."); if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != 3) throw new ArgumentException("Currency must be a three-letter code."); if (!Enum.IsDefined(interval)) throw new ArgumentException("Billing interval is invalid."); var p=new Plan{Name=name.Trim(),Price=price,Currency=currency.Trim().ToUpperInvariant(),Interval=interval}; await repo.AddPlanAsync(p,ct); await repo.SaveChangesAsync(ct); return p; }
 public Task<List<Plan>> GetAllAsync(CancellationToken ct)=>repo.GetPlansAsync(ct);
}
