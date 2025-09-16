using AmazonSellerApi.Models;

namespace AmazonSellerApi.Interfaces;

public interface ISKUService
{
    Task<IEnumerable<SKU>> GetAllSKUsAsync();
    Task<SKU?> GetSKUByIdAsync(int id);
    Task<SKU> CreateSKUAsync(SKU sku);
    Task UpdateSKUAsync(SKU sku);
    Task DeleteSKUAsync(int id);
    Task<IEnumerable<SKU>> GetSKUsWithDetailsAsync();
    Task<decimal> CalculateSKUProfitAsync(int skuId);
    Task<bool> UpdateSKUPricesAsync(int skuId, decimal sellingPrice, decimal amazonFee);
}