using SubscriptionBilling.Entities; namespace SubscriptionBilling.API.DTOs.Plans; public sealed record CreatePlanRequest(string Name,decimal Price,string Currency,BillingInterval Interval);
