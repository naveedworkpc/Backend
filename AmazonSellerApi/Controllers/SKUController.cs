using Microsoft.AspNetCore.Mvc;
using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace AmazonSellerApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SKUController : ControllerBase
{
    private readonly ISKUService _skuService;

    public SKUController(ISKUService skuService)
    {
        _skuService = skuService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SKU>>> GetSKUs()
    {
        var skus = await _skuService.GetAllSKUsAsync();
        return Ok(skus);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SKU>> GetSKU(int id)
    {
        var sku = await _skuService.GetSKUByIdAsync(id);
        if (sku == null)
        {
            return NotFound();
        }
        return Ok(sku);
    }

    [HttpPost]
    public async Task<ActionResult<SKU>> CreateSKU(SKU sku)
    {
        var createdSku = await _skuService.CreateSKUAsync(sku);
        return CreatedAtAction(nameof(GetSKU), new { id = createdSku.SKUId }, createdSku);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSKU(int id, SKU sku)
    {
        if (id != sku.SKUId)
        {
            return BadRequest();
        }

        await _skuService.UpdateSKUAsync(sku);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSKU(int id)
    {
        await _skuService.DeleteSKUAsync(id);
        return NoContent();
    }

    [HttpGet("details")]
    public async Task<ActionResult<IEnumerable<SKU>>> GetSKUsWithDetails()
    {
        var skus = await _skuService.GetSKUsWithDetailsAsync();
        return Ok(skus);
    }

    [HttpGet("{id}/profit")]
    public async Task<ActionResult<decimal>> GetSKUProfit(int id)
    {
        var profit = await _skuService.CalculateSKUProfitAsync(id);
        return Ok(profit);
    }

    [HttpPut("{id}/prices")]
    public async Task<IActionResult> UpdateSKUPrices(int id, [FromBody] UpdatePricesRequest request)
    {
        var success = await _skuService.UpdateSKUPricesAsync(id, request.SellingPrice, request.AmazonFee);
        if (!success)
        {
            return BadRequest();
        }
        return NoContent();
    }
}

public class UpdatePricesRequest
{
    public decimal SellingPrice { get; set; }
    public decimal AmazonFee { get; set; }
}