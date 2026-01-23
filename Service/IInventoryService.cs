using DotnetInventory.Domain;

namespace DotnetInventory.Services;

public interface IInventoryService
{
    Task<Product> AddProductAsync(Product product);
    Task<List<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(Guid id);
    Task<Product?> UpdateProductPriceAsync(Guid id, decimal price);
    Task<Product?> UpdateProductQuantityAsync(Guid id, int quantity);
    Task<bool> DeleteProductAsync(Guid id);
}