using AmazonSellerApi.Models;

namespace AmazonSellerApi.Interfaces;

public interface ISKURepository
{
    // EF Core methods
    Task<IEnumerable<SKU>> GetAllSKUsAsync();
    Task<SKU?> GetSKUByIdAsync(int id);
    Task<SKU> CreateSKUAsync(SKU sku);
    Task UpdateSKUAsync(SKU sku);
    Task DeleteSKUAsync(int id);
    
    // Stored Procedure methods
    Task<IEnumerable<SKU>> GetSKUsWithDetailsSPAsync();
    Task<decimal> CalculateSKUProfitSPAsync(int skuId);
    Task<bool> UpdateSKUPricesSPAsync(int skuId, decimal sellingPrice, decimal amazonFee);
}