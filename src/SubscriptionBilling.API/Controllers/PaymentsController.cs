using Microsoft.AspNetCore.Mvc;
using SubscriptionBilling.API.DTOs.Payments;
using SubscriptionBilling.Business;
using SubscriptionBilling.Entities;

namespace SubscriptionBilling.API.Controllers;

[ApiController]
[Route("api/payments")]
public sealed class PaymentsController(IPaymentService service, IBillingRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PaymentResponse>>> GetAll(CancellationToken ct)
    {
        var payments = await repo.GetPaymentsAsync(ct);
        return Ok(payments.Select(Map).ToList());
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> Pay(PayInvoiceRequest request, [FromHeader(Name = "Idempotency-Key")] string? key, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(key))
            return BadRequest(new { error = "Idempotency-Key header is required." });

        var payment = await service.PayAsync(request.InvoiceId, key, ct);
        return Ok(Map(payment));
    }

    private static PaymentResponse Map(Payment x) => new(x.Id, x.InvoiceId, x.Amount, x.Currency, (int)x.Status, x.ProviderReference, x.ProcessedUtc);
}
