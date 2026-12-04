using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Business;
public sealed class CustomerService(ICustomerRepository repo) {
 public async Task<Customer> CreateAsync(string name,string email,CancellationToken ct) { if(string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required."); if(string.IsNullOrWhiteSpace(email)||!email.Contains('@')) throw new ArgumentException("Valid email is required."); var c=new Customer{Name=name.Trim(),Email=email.Trim().ToLowerInvariant()}; await repo.AddCustomerAsync(c,ct); await repo.SaveChangesAsync(ct); return c; }
 public Task<Customer?> GetAsync(Guid id,CancellationToken ct)=>repo.GetCustomerAsync(id,ct);
 public Task<List<Customer>> GetAllAsync(CancellationToken ct)=>repo.GetCustomersAsync(ct);
}
