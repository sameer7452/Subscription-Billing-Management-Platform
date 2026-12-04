using System.Net.Http.Json;
using SubscriptionBilling.Web.Models;
namespace SubscriptionBilling.Web.Services;
public sealed class BillingApiClient(HttpClient http)
{
    public async Task<List<CustomerViewModel>> GetCustomersAsync(CancellationToken ct = default) => await http.GetFromJsonAsync<List<CustomerViewModel>>("api/customers", ct) ?? [];

    public async Task<CustomerViewModel?> CreateCustomerAsync(CreateCustomerViewModel m, CancellationToken ct = default) { var r = await http.PostAsJsonAsync("api/customers", new { name = m.Name, email = m.Email }, ct); r.EnsureSuccessStatusCode(); return await r.Content.ReadFromJsonAsync<CustomerViewModel>(cancellationToken: ct); }

    public async Task<List<PlanViewModel>> GetPlansAsync(CancellationToken ct = default) => await http.GetFromJsonAsync<List<PlanViewModel>>("api/plans", ct) ?? [];

    public async Task<PlanViewModel?> CreatePlanAsync(CreatePlanViewModel m, CancellationToken ct = default) { var r = await http.PostAsJsonAsync("api/plans", new { name = m.Name, price = m.Price, currency = m.Currency, interval = m.Interval }, ct); r.EnsureSuccessStatusCode(); return await r.Content.ReadFromJsonAsync<PlanViewModel>(cancellationToken: ct); }

    public async Task<List<SubscriptionViewModel>> GetSubscriptionsAsync(CancellationToken ct = default) => await http.GetFromJsonAsync<List<SubscriptionViewModel>>("api/subscriptions", ct) ?? [];

    public async Task CreateSubscriptionAsync(CreateSubscriptionViewModel m, CancellationToken ct = default) { var r = await http.PostAsJsonAsync("api/subscriptions", new { customerId = m.CustomerId, planId = m.PlanId }, ct); r.EnsureSuccessStatusCode(); }

    public async Task<List<InvoiceViewModel>> GetInvoicesAsync(CancellationToken ct = default) => await http.GetFromJsonAsync<List<InvoiceViewModel>>("api/invoices", ct) ?? [];

    public async Task<List<PaymentViewModel>> GetPaymentsAsync(CancellationToken ct = default) => await http.GetFromJsonAsync<List<PaymentViewModel>>("api/payments", ct) ?? [];

    public async Task PayInvoiceAsync(Guid invoiceId, CancellationToken ct = default) { using var req = new HttpRequestMessage(HttpMethod.Post, "api/payments") { Content = JsonContent.Create(new { invoiceId }) }; req.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("N")); var r = await http.SendAsync(req, ct); r.EnsureSuccessStatusCode(); }
}
