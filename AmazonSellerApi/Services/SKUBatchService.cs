using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Models;

namespace AmazonSellerApi.Services;

public class SKUBatchService : ISKUBatchService
{
    private readonly ISKUBatchRepository _batchRepository;

    public SKUBatchService(ISKUBatchRepository batchRepository)
    {
        _batchRepository = batchRepository;
    }

    public async Task<int> ApproveBulkSummaryAsync(DateTime executionDate, string userId, string searchComponent, int? batchId)
    {
        return await _batchRepository.ApproveBulkSummaryAsync(executionDate, userId, searchComponent, batchId);
    }

    public async Task SetCurrentSellerAsync(string username)
    {
        await _batchRepository.SetCurrentSellerAsync(username);
    }

    public async Task<IEnumerable<SkuBulkExecution>> GetBulkExecutionsAsync(int? batchId = null)
    {
        return await _batchRepository.GetBulkExecutionsAsync(batchId);
    }

    public async Task<IEnumerable<BatchProcess>> GetBatchProcessesAsync()
    {
        return await _batchRepository.GetBatchProcessesAsync();
    }

    public async Task<int> CancelBatchProcessAsync(int batchId)
    {
        return await _batchRepository.CancelBatchProcessAsync(batchId);
    }

    public async Task<IEnumerable<Category>> GetCategoriesByBundleTypeAsync(int bundleTypeId, int? skuId = null)
    {
        return await _batchRepository.GetCategoriesByBundleTypeAsync(bundleTypeId, skuId);
    }
}