using DotnetInventory.Domain;
using DotnetInventory.DTOs;

namespace DotnetInventory.Services;

public interface IInventoryService
{
    Task<Product> AddProductAsync(CreateProductRequest product);
    Task<PagedResult<Product>> GetAllProductsAsync(ProductFilter filter);
    Task<Product?> GetProductByIdAsync(Guid id);
    Task<Product?> UpdateProductPriceAsync(Guid id, decimal price);
    Task<Product?> UpdateProductQuantityAsync(Guid id, int quantity);
    Task<bool> DeleteProductAsync(Guid id);
}