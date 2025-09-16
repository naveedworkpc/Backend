using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Models;

namespace AmazonSellerApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ComponentController : ControllerBase
{
    private readonly IComponentService _componentService;

    public ComponentController(IComponentService componentService)
    {
        _componentService = componentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Component>>> GetComponents()
    {
        var components = await _componentService.GetAllComponentsAsync();
        return Ok(components);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Component>> GetComponent(int id)
    {
        var component = await _componentService.GetComponentByIdAsync(id);
        if (component == null)
        {
            return NotFound();
        }
        return Ok(component);
    }

    [HttpPost]
    public async Task<ActionResult<Component>> CreateComponent(Component component)
    {
        var createdComponent = await _componentService.CreateComponentAsync(component);
        return CreatedAtAction(nameof(GetComponent), new { id = createdComponent.ComponentId }, createdComponent);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateComponent(int id, Component component)
    {
        if (id != component.ComponentId)
        {
            return BadRequest();
        }

        var updatedComponent = await _componentService.UpdateComponentAsync(id, component);
        if (updatedComponent == null)
        {
            return NotFound();
        }
        return Ok(updatedComponent);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteComponent(int id)
    {
        var result = await _componentService.DeleteComponentAsync(id);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("{id}/images")]
    public async Task<ActionResult<IEnumerable<ComponentImage>>> GetComponentImages(int id)
    {
        var images = await _componentService.GetComponentImagesAsync(id);
        return Ok(images);
    }

    [HttpPost("{id}/images")]
    public async Task<ActionResult<ComponentImage>> AddComponentImage(int id, ComponentImage image)
    {
        var addedImage = await _componentService.AddComponentImageAsync(id, image);
        return CreatedAtAction(nameof(GetComponentImages), new { id }, addedImage);
    }

    [HttpDelete("images/{imageId}")]
    public async Task<IActionResult> DeleteComponentImage(int imageId)
    {
        var result = await _componentService.DeleteComponentImageAsync(imageId);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("{id}/bundles")]
    public async Task<ActionResult<IEnumerable<Bundletype>>> GetComponentBundles(int id)
    {
        var bundles = await _componentService.GetComponentBundlesAsync(id);
        return Ok(bundles);
    }

    [HttpPost("{componentId}/bundles/{bundleTypeId}")]
    public async Task<IActionResult> AssignComponentToBundle(int componentId, int bundleTypeId)
    {
        var result = await _componentService.AssignComponentToBundleAsync(componentId, bundleTypeId);
        if (!result)
        {
            return BadRequest();
        }
        return NoContent();
    }

    [HttpDelete("{componentId}/bundles/{bundleTypeId}")]
    public async Task<IActionResult> RemoveComponentFromBundle(int componentId, int bundleTypeId)
    {
        var result = await _componentService.RemoveComponentFromBundleAsync(componentId, bundleTypeId);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }
}