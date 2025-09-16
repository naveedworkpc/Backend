using AmazonSellerApi.Models;

namespace AmazonSellerApi.Interfaces;

public interface IComponentService
{
    Task<IEnumerable<Component>> GetAllComponentsAsync();
    Task<Component?> GetComponentByIdAsync(int id);
    Task<Component> CreateComponentAsync(Component component);
    Task<Component?> UpdateComponentAsync(int id, Component component);
    Task<bool> DeleteComponentAsync(int id);
    Task<IEnumerable<ComponentImage>> GetComponentImagesAsync(int componentId);
    Task<ComponentImage> AddComponentImageAsync(int componentId, ComponentImage image);
    Task<bool> DeleteComponentImageAsync(int imageId);
    Task<IEnumerable<Bundletype>> GetComponentBundlesAsync(int componentId);
    Task<bool> AssignComponentToBundleAsync(int componentId, int bundleTypeId);
    Task<bool> RemoveComponentFromBundleAsync(int componentId, int bundleTypeId);
}