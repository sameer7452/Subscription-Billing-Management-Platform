namespace SubscriptionBilling.API.DTOs.Subscriptions;

public sealed record SubscriptionResponse(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    string CustomerEmail,
    Guid PlanId,
    string PlanName,
    decimal PlanPrice,
    string PlanCurrency,
    string Status,
    DateTime StartUtc,
    DateTime CurrentPeriodStartUtc,
    DateTime CurrentPeriodEndUtc,
    DateTime? CancelledUtc
);
