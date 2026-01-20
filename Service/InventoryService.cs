using DotnetInventory.Domain;

namespace DotnetInventory.Services;

public class InventoryService : IInventoryService
{
    // In-memory storage (Singleton scope recommended in Program.cs)
    private readonly List<Product> _products = new();

    public Task<Product> AddProductAsync(Product product)
    {
        _products.Add(product);
        return Task.FromResult(product);
    }

    public Task<List<Product>> GetAllProductsAsync()
    {
        return Task.FromResult(_products.ToList());
    }

    public Task<Product?> GetProductByIdAsync(Guid id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(product);
    }

    public async Task<Product?> UpdateProductPriceAsync(Guid id, decimal price)
    {
        var existing = await GetProductByIdAsync(id);
        if (existing is null) return null;

        var updated = existing.UpdatePrice(price);
        
        // Swap implementation for immutable record/class
        _products.Remove(existing);
        _products.Add(updated);

        return updated;
    }

    public async Task<Product?> UpdateProductQuantityAsync(Guid id, int quantity)
    {
        var existing = await GetProductByIdAsync(id);
        if (existing is null) return null;

        var updated = existing.UpdateQuantity(quantity);

        _products.Remove(existing);
        _products.Add(updated);

        return updated;
    }

    public async Task<bool> DeleteProductAsync(Guid id)
    {
        var existing = await GetProductByIdAsync(id);
        if (existing is null) return false;

        _products.Remove(existing);
        return true;
    }
}