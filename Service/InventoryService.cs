using DotnetInventory.Domain;
using DotnetInventory.Data;
using Microsoft.EntityFrameworkCore;

namespace DotnetInventory.Services;

public class InventoryService : IInventoryService
{
    private readonly InventoryDbContext _context;

    public InventoryService(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Product> AddProductAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(Guid id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<Product?> UpdateProductPriceAsync(Guid id, decimal price)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return null;

        // Update the tracked entity directly
        product.Price = price;
        
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> UpdateProductQuantityAsync(Guid id, int quantity)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return null;

        product.Quantity = quantity;
        
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteProductAsync(Guid id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }
}