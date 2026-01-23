using DotnetInventory.Domain;
using DotnetInventory.DTOs;
using DotnetInventory.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetInventory.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IInventoryService _service;

    public ProductsController(IInventoryService service)
    {
        _service = service;
    }

    // User or Admin can list/search
    [HttpGet]
    [Authorize(Roles = "User,Admin")] 
    public async Task<ActionResult<PagedResult<ProductResponse>>> GetAll([FromQuery] ProductFilter filter)
    {
        var pagedProducts = await _service.GetAllProductsAsync(filter);
        
        // Map Domain Products to DTOs
        var responseItems = pagedProducts.Items
            .Select(p => new ProductResponse(p.Id, p.Name, p.Price, p.Quantity))
            .ToList();

        var response = new PagedResult<ProductResponse>(
            responseItems, 
            pagedProducts.TotalCount, 
            pagedProducts.PageNumber, 
            pagedProducts.PageSize
        );

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id)
    {
        var product = await _service.GetProductByIdAsync(id);
        if (product is null) return NotFound();

        return Ok(new ProductResponse(product.Id, product.Name, product.Price, product.Quantity));
    }

    // Only Admin can Create/Update/Delete
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> Create(CreateProductRequest request)
    {
        // TODO MOVE create product inside service layer
        var newProduct = new Product(Guid.NewGuid(), request.Name, request.Price, request.Quantity);
        await _service.AddProductAsync(newProduct);

        var response = new ProductResponse(newProduct.Id, newProduct.Name, newProduct.Price, newProduct.Quantity);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}/price")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> UpdatePrice(Guid id, UpdatePriceRequest request)
    {
        var updatedProduct = await _service.UpdateProductPriceAsync(id, request.NewPrice);
        if (updatedProduct is null) return NotFound();

        return Ok(new ProductResponse(updatedProduct.Id, updatedProduct.Name, updatedProduct.Price, updatedProduct.Quantity));
    }

    [HttpPut("{id:guid}/quantity")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponse>> UpdateQuantity(Guid id, UpdateQuantityRequest request)
    {
        var updatedProduct = await _service.UpdateProductQuantityAsync(id, request.NewQuantity);
        if (updatedProduct is null) return NotFound();
        // TODO use DTO for responses
        return Ok(new ProductResponse(updatedProduct.Id, updatedProduct.Name, updatedProduct.Price, updatedProduct.Quantity));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var success = await _service.DeleteProductAsync(id);
        // TODO add global exception
        if (!success) return NotFound();
        return NoContent();
    }
}