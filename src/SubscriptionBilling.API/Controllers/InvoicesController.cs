using Microsoft.AspNetCore.Mvc;
using SubscriptionBilling.API.DTOs.Invoices;
using SubscriptionBilling.Business;
using SubscriptionBilling.Entities;

namespace SubscriptionBilling.API.Controllers;

[ApiController]
[Route("api/invoices")]
public sealed class InvoicesController(IBillingRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<InvoiceResponse>>> GetAll(CancellationToken ct)
    {
        var invoices = await repo.GetInvoicesAsync(ct);
        return Ok(invoices.Select(Map).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<InvoiceResponse>> Get(Guid id, CancellationToken ct)
    {
        var invoice = await repo.GetInvoiceAsync(id, ct);
        return invoice is null ? NotFound() : Ok(Map(invoice));
    }

    private static InvoiceResponse Map(Invoice x) => new(x.Id, x.SubscriptionId, x.InvoiceNumber, x.Amount, x.Currency, (int)x.Status, x.IssuedUtc, x.DueUtc);
}
