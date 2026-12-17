using Microsoft.AspNetCore.Mvc;
using WarehouseErp.Api.Application.DTOs;
using WarehouseErp.Api.Application.Services;

namespace WarehouseErp.Api.Controllers;

[ApiController]
[Route("api/erp")]
public class InvoicesController : ControllerBase
{
    private readonly IAccountingService _accountingService;

    public InvoicesController(IAccountingService accountingService)
    {
        _accountingService = accountingService;
    }

    [HttpGet("invoices")]
    public async Task<ActionResult<List<B2bInvoiceDto>>> GetInvoices(CancellationToken ct)
    {
        return Ok(await _accountingService.GetInvoicesAsync(ct));
    }

    [HttpPost("invoices")]
    public async Task<ActionResult<B2bInvoiceDto>> CreateInvoice(
        [FromBody] CreateB2bInvoiceRequest request,
        CancellationToken ct)
    {
        var created = await _accountingService.CreateB2bInvoiceAsync(request, ct);
        return CreatedAtAction(nameof(GetInvoices), new { id = created.Id }, created);
    }

    [HttpGet("accounting/journals")]
    public async Task<ActionResult<List<JournalEntryDto>>> GetJournals(
        [FromQuery] string? referenceNo,
        CancellationToken ct)
    {
        return Ok(await _accountingService.GetJournalEntriesAsync(referenceNo, ct));
    }
}
