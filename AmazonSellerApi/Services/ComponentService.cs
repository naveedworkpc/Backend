using AmazonSellerApi.Models;
using AmazonSellerApi.Interfaces;

namespace AmazonSellerApi.Services;

public class ComponentService : IComponentService
{
    private readonly IComponentRepository _repository;

    public ComponentService(IComponentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Component>> GetAllComponentsAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Component?> GetComponentByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Component> CreateComponentAsync(Component component)
    {
        // Set audit fields
        component.CreatedDate = DateTime.UtcNow;
        component.CreatedBy = GetCurrentUser(); // Implement this method to get the current user

        return await _repository.CreateAsync(component);
    }

    public async Task<Component?> UpdateComponentAsync(int id, Component component)
    {
        var existingComponent = await _repository.GetByIdAsync(id);
        if (existingComponent == null)
        {
            return null;
        }

        // Update audit fields
        component.UpdatedDate = DateTime.UtcNow;
        component.UpdatedBy = GetCurrentUser(); // Implement this method to get the current user
        component.CreatedBy = existingComponent.CreatedBy;
        component.CreatedDate = existingComponent.CreatedDate;

        return await _repository.UpdateAsync(component);
    }

    public async Task<bool> DeleteComponentAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<IEnumerable<ComponentImage>> GetComponentImagesAsync(int componentId)
    {
        return await _repository.GetImagesAsync(componentId);
    }

    public async Task<ComponentImage> AddComponentImageAsync(int componentId, ComponentImage image)
    {
        // Set component ID and audit fields
        image.ComponentId = componentId;
        image.CreatedDate = DateTime.UtcNow.ToString();
        image.CreatedBy = GetCurrentUser();

        return await _repository.AddImageAsync(image);
    }

    public async Task<bool> DeleteComponentImageAsync(int imageId)
    {
        return await _repository.DeleteImageAsync(imageId);
    }

    public async Task<IEnumerable<Bundletype>> GetComponentBundlesAsync(int componentId)
    {
        return await _repository.GetBundlesAsync(componentId);
    }

    public async Task<bool> AssignComponentToBundleAsync(int componentId, int bundleTypeId)
    {
        return await _repository.AssignBundleAsync(componentId, bundleTypeId);
    }

    public async Task<bool> RemoveComponentFromBundleAsync(int componentId, int bundleTypeId)
    {
        return await _repository.RemoveBundleAsync(componentId, bundleTypeId);
    }

    private string GetCurrentUser()
    {
        // TODO: Implement this method to get the current user from HttpContext
        // This should be implemented using dependency injection of IHttpContextAccessor
        return "system"; // Temporary placeholder
    }
}