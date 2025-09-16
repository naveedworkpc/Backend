using Microsoft.EntityFrameworkCore;
using AmazonSellerApi.Data;
using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Models;
using Microsoft.Data.SqlClient;
using System.Runtime.CompilerServices;

namespace AmazonSellerApi.Repositories;

public class SKUBatchRepository : ISKUBatchRepository
{
    private readonly AmazonSellerContext _context;

    public SKUBatchRepository(AmazonSellerContext context)
    {
        _context = context;
    }

    public async Task<int> ApproveBulkSummaryAsync(DateTime executionDate, string userId, string searchComponent, int? batchId)
    {
        var formattedSql = FormattableStringFactory.Create(
            "EXEC [dbo].[SKU_ApproveBulksummary] {0}, {1}, {2}, {3}",
            executionDate, userId, searchComponent, batchId ?? (object)DBNull.Value);

        var result = await _context.Database
            .SqlQuery<int>(formattedSql)
            .FirstOrDefaultAsync();

        return result;
    }

    public async Task SetCurrentSellerAsync(string username)
    {
        var formattedSql = FormattableStringFactory.Create(
            "EXEC [dbo].[SetCurrentSeller] {0}", username);

        await _context.Database
            .ExecuteSqlInterpolatedAsync(formattedSql);
    }

    public async Task<IEnumerable<SkuBulkExecution>> GetBulkExecutionsAsync(int? batchId = null)
    {
        var query = _context.Set<SkuBulkExecution>().AsQueryable();
        
        if (batchId.HasValue)
        {
            query = query.Where(x => x.BatchId == batchId);
        }

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<BatchProcess>> GetBatchProcessesAsync()
    {
        return await _context.Set<BatchProcess>().ToListAsync();
    }

    public async Task<int> CancelBatchProcessAsync(int batchId)
    {
        var formattedSql = FormattableStringFactory.Create(
            "EXEC [dbo].[SKU_CancelBatchProcess] {0}", 
            batchId);

        var result = await _context.Database
            .SqlQuery<int>(formattedSql)
            .FirstOrDefaultAsync();

        return result;
    }

    public async Task<IEnumerable<Category>> GetCategoriesByBundleTypeAsync(int bundleTypeId, int? skuId = null)
    {
        var formattedSql = FormattableStringFactory.Create(
            "EXEC [dbo].[SKU_GetAllCategoryBybundleType] {0}, {1}", 
            bundleTypeId, 
            skuId ?? (object)DBNull.Value);

        return await _context.Database
            .SqlQuery<Category>(formattedSql)
            .ToListAsync();
    }
}