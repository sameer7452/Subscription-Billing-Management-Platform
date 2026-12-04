namespace SubscriptionBilling.Web.Models;
public sealed class CustomerViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime CreatedUtc { get; set; }
    public List<object> Subscriptions { get; set; } = [];
}
