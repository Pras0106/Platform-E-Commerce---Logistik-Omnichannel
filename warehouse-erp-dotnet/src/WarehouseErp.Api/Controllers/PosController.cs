using Microsoft.AspNetCore.Mvc;
using WarehouseErp.Api.Application.DTOs;
using WarehouseErp.Api.Application.Services;

namespace WarehouseErp.Api.Controllers;

[ApiController]
[Route("api/erp/pos")]
public class PosController : ControllerBase
{
    private readonly IPosService _posService;

    public PosController(IPosService posService)
    {
        _posService = posService;
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<PosCheckoutResponse>> Checkout(
        [FromBody] PosCheckoutRequest request,
        CancellationToken ct)
    {
        var result = await _posService.CheckoutAsync(request, ct);
        return Ok(result);
    }
}
