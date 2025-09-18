using Microsoft.AspNetCore.Mvc;
using Cart.Application.Interfaces;
using Cart.Application.Dtos;
using Cart.Common.Web;

namespace Cart.Api.Controllers;

[ApiController]
[Route("v1/[controller]")]
public sealed class CartController : ControllerBase
{
    readonly ICartService _svc;
    public CartController(ICartService svc) => _svc = svc;

    [HttpPost("items")]
    public async Task<IActionResult> Add([FromBody] AddItemDto dto, CancellationToken ct)
    {
        var r = await _svc.AddItemAsync(dto, ct);
        if (!r.Success) return r.ToProblem(HttpContext.TraceIdentifier);
        return Ok(new { success = true, data = r.Data, traceId = HttpContext.TraceIdentifier });
    }

    [HttpPut("items/{productId:long}")]
    public async Task<IActionResult> Update(long productId, [FromBody] UpdateItemDto dto, CancellationToken ct)
    {
        dto = dto with { ProductId = productId };
        var r = await _svc.UpdateItemAsync(dto, ct);
        if (!r.Success) return r.ToProblem(HttpContext.TraceIdentifier);
        return Ok(new { success = true, data = r.Data, traceId = HttpContext.TraceIdentifier });
    }

    [HttpPatch("items/{productId:long}/quantity")]
    public async Task<IActionResult> ChangeQty(long productId, [FromBody] ChangeQtyDto dto, CancellationToken ct)
    {
        dto = dto with { ProductId = productId };
        var r = await _svc.ChangeQuantityAsync(dto, ct);
        if (!r.Success) return r.ToProblem(HttpContext.TraceIdentifier);
        return Ok(new { success = true, data = r.Data, traceId = HttpContext.TraceIdentifier });
    }

    [HttpDelete("items/{productId:long}")]
    public async Task<IActionResult> Remove(long productId, CancellationToken ct)
    {
        var r = await _svc.RemoveItemAsync(productId, ct);
        if (!r.Success) return r.ToProblem(HttpContext.TraceIdentifier);
        return Ok(new { success = true, data = r.Data, traceId = HttpContext.TraceIdentifier });
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var r = await _svc.GetCartAsync(null, ct);
        return Ok(new { success = true, data = r.Data, traceId = HttpContext.TraceIdentifier });
    }
}
