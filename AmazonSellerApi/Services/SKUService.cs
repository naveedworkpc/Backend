using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Models;

namespace AmazonSellerApi.Services;

public class SKUService : ISKUService
{
    private readonly ISKURepository _skuRepository;

    public SKUService(ISKURepository skuRepository)
    {
        _skuRepository = skuRepository;
    }

    public async Task<IEnumerable<SKU>> GetAllSKUsAsync()
    {
        return await _skuRepository.GetAllSKUsAsync();
    }

    public async Task<SKU?> GetSKUByIdAsync(int id)
    {
        return await _skuRepository.GetSKUByIdAsync(id);
    }

    public async Task<SKU> CreateSKUAsync(SKU sku)
    {
        // Add any business logic/validation here
        return await _skuRepository.CreateSKUAsync(sku);
    }

    public async Task UpdateSKUAsync(SKU sku)
    {
        // Add any business logic/validation here
        await _skuRepository.UpdateSKUAsync(sku);
    }

    public async Task DeleteSKUAsync(int id)
    {
        await _skuRepository.DeleteSKUAsync(id);
    }

    public async Task<IEnumerable<SKU>> GetSKUsWithDetailsAsync()
    {
        return await _skuRepository.GetSKUsWithDetailsSPAsync();
    }

    public async Task<decimal> CalculateSKUProfitAsync(int skuId)
    {
        return await _skuRepository.CalculateSKUProfitSPAsync(skuId);
    }

    public async Task<bool> UpdateSKUPricesAsync(int skuId, decimal sellingPrice, decimal amazonFee)
    {
        return await _skuRepository.UpdateSKUPricesSPAsync(skuId, sellingPrice, amazonFee);
    }
}