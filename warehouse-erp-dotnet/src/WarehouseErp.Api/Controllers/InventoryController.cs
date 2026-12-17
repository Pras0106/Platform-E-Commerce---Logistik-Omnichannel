using Microsoft.AspNetCore.Mvc;
using WarehouseErp.Api.Application.DTOs;
using WarehouseErp.Api.Application.Services;

namespace WarehouseErp.Api.Controllers;

[ApiController]
[Route("api/erp/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet]
    public async Task<ActionResult<List<InventoryItemDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await _inventoryService.GetAllAsync(ct));
    }

    [HttpGet("{sku}")]
    public async Task<ActionResult<InventoryItemDto>> GetBySku(string sku, CancellationToken ct)
    {
        return Ok(await _inventoryService.GetBySkuAsync(sku, ct));
    }

    [HttpPost("sync-sku")]
    public async Task<ActionResult<InventoryItemDto>> SyncSku([FromBody] SyncSkuRequest request, CancellationToken ct)
    {
        var result = await _inventoryService.SyncSkuAsync(request, ct);
        return Ok(result);
    }

    [HttpPost("allocate")]
    public async Task<ActionResult<AllocateInventoryResponse>> Allocate(
        [FromBody] AllocateInventoryRequest request,
        CancellationToken ct)
    {
        var result = await _inventoryService.AllocateForOrderAsync(request, ct);
        return Ok(result);
    }
}
