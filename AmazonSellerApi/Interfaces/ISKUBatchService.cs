using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Models;

namespace AmazonSellerApi.Services;

public interface ISKUBatchService
{
    Task<int> ApproveBulkSummaryAsync(DateTime executionDate, string userId, string searchComponent, int? batchId);
    Task SetCurrentSellerAsync(string username);
    Task<IEnumerable<SkuBulkExecution>> GetBulkExecutionsAsync(int? batchId = null);
    Task<IEnumerable<BatchProcess>> GetBatchProcessesAsync();
    Task<int> CancelBatchProcessAsync(int batchId);
    Task<IEnumerable<Category>> GetCategoriesByBundleTypeAsync(int bundleTypeId, int? skuId = null);
}