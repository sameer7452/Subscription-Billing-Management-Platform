namespace SubscriptionBilling.API.DTOs.Subscriptions; 

public sealed record CreateSubscriptionRequest(Guid CustomerId,Guid PlanId);
