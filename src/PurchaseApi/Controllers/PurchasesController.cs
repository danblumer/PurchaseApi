using Microsoft.AspNetCore.Mvc;
using PurchaseApi.DTOs;
using PurchaseApi.Services;
using System.Globalization;

namespace PurchaseApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _svc;

    public PurchasesController(IPurchaseService svc)
    {
        _svc = svc;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePurchaseDto dto)
    {
        var ok = DateOnly.Parse(dto.TransactionDate, CultureInfo.InvariantCulture);
        var p = await _svc.CreateAsync(dto.Description, ok, dto.AmountUsd);
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var p = await _svc.GetAsync(id);
        if (p == null) return NotFound();
        return Ok(p);
    }

    [HttpGet("{id:guid}/convert")]
    public async Task<IActionResult> Convert(Guid id, [FromQuery] string currency)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3) return BadRequest("currency query param required and must be ISO 3-letter code");
        try
        {
            var res = await _svc.ConvertAsync(id, currency.ToUpperInvariant());
            return Ok(res);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return UnprocessableEntity(new { error = ex.Message });
        }
    }
}
