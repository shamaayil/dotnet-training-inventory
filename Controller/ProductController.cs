using DotnetInventory.Domain;
using DotnetInventory.DTOs;
using DotnetInventory.Services;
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

    // GET /api/products
    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> GetAll()
    {
        var products = await _service.GetAllProductsAsync();
        var response = products.Select(p => new ProductResponse(p.Id, p.Name, p.Price, p.Quantity));
        return Ok(response);
    }

    // GET /api/products/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id)
    {
        var product = await _service.GetProductByIdAsync(id);
        if (product is null) return NotFound();

        return Ok(new ProductResponse(product.Id, product.Name, product.Price, product.Quantity));
    }

    // POST /api/products
    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(CreateProductRequest request)
    {
        var newProduct = new Product(Guid.NewGuid(), request.Name, request.Price, request.Quantity);
        await _service.AddProductAsync(newProduct);

        var response = new ProductResponse(newProduct.Id, newProduct.Name, newProduct.Price, newProduct.Quantity);
        
        // Returns 201 Created with Location header
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    // PUT /api/products/{id}/price
    [HttpPut("{id:guid}/price")]
    public async Task<ActionResult<ProductResponse>> UpdatePrice(Guid id, UpdatePriceRequest request)
    {
        var updatedProduct = await _service.UpdateProductPriceAsync(id, request.NewPrice);
        
        if (updatedProduct is null) return NotFound();

        return Ok(new ProductResponse(updatedProduct.Id, updatedProduct.Name, updatedProduct.Price, updatedProduct.Quantity));
    }

    // PUT /api/products/{id}/quantity
    [HttpPut("{id:guid}/quantity")]
    public async Task<ActionResult<ProductResponse>> UpdateQuantity(Guid id, UpdateQuantityRequest request)
    {
        var updatedProduct = await _service.UpdateProductQuantityAsync(id, request.NewQuantity);

        if (updatedProduct is null) return NotFound();

        return Ok(new ProductResponse(updatedProduct.Id, updatedProduct.Name, updatedProduct.Price, updatedProduct.Quantity));
    }

    // DELETE /api/products/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var success = await _service.DeleteProductAsync(id);
        
        if (!success) return NotFound();

        return NoContent(); // 204 No Content
    }
}