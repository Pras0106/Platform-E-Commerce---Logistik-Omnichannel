using Microsoft.AspNetCore.Mvc;
using WarehouseErp.Api.Application.DTOs;
using WarehouseErp.Api.Application.Services;

namespace WarehouseErp.Api.Controllers;

[ApiController]
[Route("api/erp/shipments")]
public class ShipmentsController : ControllerBase
{
    private readonly IShipmentService _shipmentService;

    public ShipmentsController(IShipmentService shipmentService)
    {
        _shipmentService = shipmentService;
    }

    [HttpGet("assigned")]
    public async Task<ActionResult<List<ShipmentDto>>> GetAssigned(
        [FromQuery] string courierId,
        CancellationToken ct)
    {
        return Ok(await _shipmentService.GetAssignedShipmentsAsync(courierId, ct));
    }

    [HttpPatch("{trackingNumber}/status")]
    public async Task<ActionResult<ShipmentDto>> UpdateStatus(
        string trackingNumber,
        [FromBody] UpdateShipmentStatusRequest request,
        CancellationToken ct)
    {
        return Ok(await _shipmentService.UpdateStatusAsync(trackingNumber, request, ct));
    }

    [HttpPost("{trackingNumber}/telemetry")]
    public async Task<ActionResult<CourierLocationDto>> RecordTelemetry(
        string trackingNumber,
        [FromBody] TelemetryRequest request,
        CancellationToken ct)
    {
        return Ok(await _shipmentService.RecordTelemetryAsync(trackingNumber, request, ct));
    }

    [HttpGet("{trackingNumber}/telemetry")]
    public async Task<ActionResult<List<CourierLocationDto>>> GetTelemetry(
        string trackingNumber,
        CancellationToken ct)
    {
        return Ok(await _shipmentService.GetTelemetryAsync(trackingNumber, ct));
    }
}
