using AmazonSellerApi.Models;
using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Data;
using Microsoft.EntityFrameworkCore;

namespace AmazonSellerApi.Repositories;

public class ComponentRepository : IComponentRepository
{
    private readonly AmazonSellerContext _context;

    public ComponentRepository(AmazonSellerContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Component>> GetAllAsync()
    {
        return await _context.Components
            .Include(c => c.Category)
            .Include(c => c.ComponentBundles)
                .ThenInclude(cb => cb.BundleType)
            .ToListAsync();
    }

    public async Task<Component?> GetByIdAsync(int id)
    {
        return await _context.Components
            .Include(c => c.Category)
            .Include(c => c.ComponentBundles)
                .ThenInclude(cb => cb.BundleType)
            .FirstOrDefaultAsync(c => c.ComponentId == id);
    }

    public async Task<Component> CreateAsync(Component component)
    {
        _context.Components.Add(component);
        await _context.SaveChangesAsync();
        return component;
    }

    public async Task<Component?> UpdateAsync(Component component)
    {
        var existingComponent = await _context.Components.FindAsync(component.ComponentId);
        if (existingComponent == null)
        {
            return null;
        }

        _context.Entry(existingComponent).CurrentValues.SetValues(component);
        await _context.SaveChangesAsync();
        return component;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var component = await _context.Components.FindAsync(id);
        if (component == null)
        {
            return false;
        }

        _context.Components.Remove(component);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ComponentImage>> GetImagesAsync(int componentId)
    {
        return await _context.ComponentImages
            .Where(ci => ci.ComponentId == componentId)
            .ToListAsync();
    }

    public async Task<ComponentImage> AddImageAsync(ComponentImage image)
    {
        _context.ComponentImages.Add(image);
        await _context.SaveChangesAsync();
        return image;
    }

    public async Task<bool> DeleteImageAsync(int imageId)
    {
        var image = await _context.ComponentImages.FindAsync(imageId);
        if (image == null)
        {
            return false;
        }

        _context.ComponentImages.Remove(image);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Bundletype>> GetBundlesAsync(int componentId)
    {
        return await _context.ComponentBundles
            .Where(cb => cb.ComponentId == componentId)
            .Select(cb => cb.BundleType)
            .ToListAsync();
    }

    public async Task<bool> AssignBundleAsync(int componentId, int bundleTypeId)
    {
        var componentBundle = new ComponentBundle
        {
            ComponentId = componentId,
            BundleTypeId = bundleTypeId
        };

        try
        {
            _context.ComponentBundles.Add(componentBundle);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> RemoveBundleAsync(int componentId, int bundleTypeId)
    {
        var componentBundle = await _context.ComponentBundles
            .FirstOrDefaultAsync(cb => cb.ComponentId == componentId && cb.BundleTypeId == bundleTypeId);

        if (componentBundle == null)
        {
            return false;
        }

        _context.ComponentBundles.Remove(componentBundle);
        await _context.SaveChangesAsync();
        return true;
    }
}