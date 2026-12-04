using Microsoft.AspNetCore.Mvc;
using SubscriptionBilling.API.DTOs.Subscriptions;
using SubscriptionBilling.Business;
using SubscriptionBilling.Data;
using SubscriptionBilling.Entities;

namespace SubscriptionBilling.API.Controllers;

[ApiController]
[Route("api/subscriptions")]
public sealed class SubscriptionsController(
    ISubscriptionService service,
    IBillingRepository repo) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateSubscriptionRequest request,
        CancellationToken ct)
    {
        var subscription = await service.CreateAsync(
            request.CustomerId,
            request.PlanId,
            ct);

        var response = MapToResponse(subscription);

        return CreatedAtAction(
            nameof(Get),
            new { id = subscription.Id },
            response);
    }

    [HttpGet]
    public async Task<ActionResult<List<SubscriptionResponse>>> GetAll(
        CancellationToken ct)
    {
        var subscriptions =
            await repo.GetSubscriptionsAsync(ct);

        return Ok(subscriptions.Select(MapToResponse).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(
        Guid id,
        CancellationToken ct)
    {
        var subscription =
            await repo.GetSubscriptionAsync(id, ct);

        if (subscription is null)
            return NotFound();

        return Ok(MapToResponse(subscription));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid id,
        CancellationToken ct)
    {
        var subscription =
            await service.CancelAsync(id, ct);

        if (subscription is null)
            return NotFound();

        return Ok(MapToResponse(subscription));
    }

    private static SubscriptionResponse MapToResponse(
        Subscription subscription)
    {
        return new SubscriptionResponse(
            subscription.Id,
            subscription.CustomerId,
            subscription.Customer?.Name ?? string.Empty,
            subscription.Customer?.Email ?? string.Empty,
            subscription.PlanId,
            subscription.Plan?.Name ?? string.Empty,
            subscription.Plan?.Price ?? 0m,
            subscription.Plan?.Currency ?? "INR",
            subscription.Status.ToString(),
            subscription.StartUtc,
            subscription.CurrentPeriodStartUtc,
            subscription.CurrentPeriodEndUtc,
            subscription.CancelledUtc
        );
    }
}