using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Business;
public interface IPlanRepository { Task<Plan?> GetPlanAsync(Guid id, CancellationToken ct); Task<List<Plan>> GetPlansAsync(CancellationToken ct); Task AddPlanAsync(Plan plan, CancellationToken ct); Task SaveChangesAsync(CancellationToken ct); }
