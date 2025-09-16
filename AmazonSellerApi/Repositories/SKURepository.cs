using Microsoft.EntityFrameworkCore;
using AmazonSellerApi.Data;
using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Models;
using Microsoft.Data.SqlClient;

namespace AmazonSellerApi.Repositories;

public class SKURepository : ISKURepository
{
    private readonly AmazonSellerContext _context;

    public SKURepository(AmazonSellerContext context)
    {
        _context = context;
    }

    // EF Core implementations
    public async Task<IEnumerable<SKU>> GetAllSKUsAsync()
    {
        return await _context.SKUs
            .Include(s => s.BundleType)
            .Include(s => s.SKUDetails)
                .ThenInclude(sd => sd.Component)
                    .ThenInclude(c => c.Category)
            .ToListAsync();
    }

    public async Task<SKU?> GetSKUByIdAsync(int id)
    {
        return await _context.SKUs
            .Include(s => s.BundleType)
            .Include(s => s.SKUDetails)
                .ThenInclude(sd => sd.Component)
                    .ThenInclude(c => c.Category)
            .FirstOrDefaultAsync(s => s.SKUId == id);
    }

    public async Task<SKU> CreateSKUAsync(SKU sku)
    {
        _context.SKUs.Add(sku);
        await _context.SaveChangesAsync();
        return sku;
    }

    public async Task UpdateSKUAsync(SKU sku)
    {
        _context.Entry(sku).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSKUAsync(int id)
    {
        var sku = await _context.SKUs.FindAsync(id);
        if (sku != null)
        {
            _context.SKUs.Remove(sku);
            await _context.SaveChangesAsync();
        }
    }

    // Stored Procedure implementations
    public async Task<IEnumerable<SKU>> GetSKUsWithDetailsSPAsync()
    {
        return await _context.SKUs
            .FromSqlRaw("EXEC GetSKUsWithDetails")
            .ToListAsync();
    }

    public async Task<decimal> CalculateSKUProfitSPAsync(int skuId)
    {
        var paramSkuId = new SqlParameter("@SKUId", skuId);
        var paramProfit = new SqlParameter
        {
            ParameterName = "@Profit",
            SqlDbType = System.Data.SqlDbType.Decimal,
            Direction = System.Data.ParameterDirection.Output,
            Precision = 18,
            Scale = 2
        };

        await _context.Database
            .ExecuteSqlRawAsync("EXEC CalculateSKUProfit @SKUId, @Profit OUTPUT",
                paramSkuId, paramProfit);

        return (decimal)paramProfit.Value;
    }

    public async Task<bool> UpdateSKUPricesSPAsync(int skuId, decimal sellingPrice, decimal amazonFee)
    {
        var result = await _context.Database
            .ExecuteSqlRawAsync("EXEC UpdateSKUPrices @SKUId, @SellingPrice, @AmazonFee",
                new SqlParameter("@SKUId", skuId),
                new SqlParameter("@SellingPrice", sellingPrice),
                new SqlParameter("@AmazonFee", amazonFee));

        return result > 0;
    }
}