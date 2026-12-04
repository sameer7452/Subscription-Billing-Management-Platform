using SubscriptionBilling.Entities;
namespace SubscriptionBilling.Business;
public interface ICustomerRepository { Task<Customer?> GetCustomerAsync(Guid id, CancellationToken ct); Task<List<Customer>> GetCustomersAsync(CancellationToken ct); Task AddCustomerAsync(Customer customer, CancellationToken ct); Task SaveChangesAsync(CancellationToken ct); }
