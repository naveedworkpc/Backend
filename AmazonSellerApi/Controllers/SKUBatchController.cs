using Microsoft.AspNetCore.Mvc;
using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Models;
using Microsoft.AspNetCore.Authorization;
using AmazonSellerApi.Services;

namespace AmazonSellerApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SKUBatchController : ControllerBase
{
    private readonly ISKUBatchService _batchService;

    public SKUBatchController(ISKUBatchService batchService)
    {
        _batchService = batchService;
    }

    [HttpPost("approve-bulk")]
    public async Task<ActionResult<int>> ApproveBulkSummary([FromBody] ApproveBulkRequest request)
    {
        var result = await _batchService.ApproveBulkSummaryAsync(
            request.ExecutionDate,
            request.UserId,
            request.SearchComponent,
            request.BatchId);
        
        return Ok(result);
    }

    [HttpPost("set-seller")]
    public async Task<IActionResult> SetCurrentSeller([FromBody] SetSellerRequest request)
    {
        await _batchService.SetCurrentSellerAsync(request.Username);
        return Ok();
    }

    [HttpGet("bulk-executions")]
    public async Task<ActionResult<IEnumerable<SkuBulkExecution>>> GetBulkExecutions([FromQuery] int? batchId)
    {
        var executions = await _batchService.GetBulkExecutionsAsync(batchId);
        return Ok(executions);
    }

    [HttpGet("batch-processes")]
    public async Task<ActionResult<IEnumerable<BatchProcess>>> GetBatchProcesses()
    {
        var processes = await _batchService.GetBatchProcessesAsync();
        return Ok(processes);
    }

    [HttpPost("cancel-batch/{batchId}")]
    public async Task<ActionResult<int>> CancelBatchProcess(int batchId)
    {
        var result = await _batchService.CancelBatchProcessAsync(batchId);
        return Ok(result);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<Category>>> GetCategoriesByBundleType(
        [FromQuery] int bundleTypeId,
        [FromQuery] int? skuId = null)
    {
        var categories = await _batchService.GetCategoriesByBundleTypeAsync(bundleTypeId, skuId);
        return Ok(categories);
    }
}

public class ApproveBulkRequest
{
    public DateTime ExecutionDate { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string SearchComponent { get; set; } = string.Empty;
    public int? BatchId { get; set; }
}

public class SetSellerRequest
{
    public string Username { get; set; } = string.Empty;
}