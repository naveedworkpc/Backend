using AmazonSellerApi.Models;

namespace AmazonSellerApi.Interfaces;

public interface IComponentRepository
{
    Task<IEnumerable<Component>> GetAllAsync();
    Task<Component?> GetByIdAsync(int id);
    Task<Component> CreateAsync(Component component);
    Task<Component?> UpdateAsync(Component component);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<ComponentImage>> GetImagesAsync(int componentId);
    Task<ComponentImage> AddImageAsync(ComponentImage image);
    Task<bool> DeleteImageAsync(int imageId);
    Task<IEnumerable<Bundletype>> GetBundlesAsync(int componentId);
    Task<bool> AssignBundleAsync(int componentId, int bundleTypeId);
    Task<bool> RemoveBundleAsync(int componentId, int bundleTypeId);
}