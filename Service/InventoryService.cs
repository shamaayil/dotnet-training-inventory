using DotnetInventory.Domain;
using DotnetInventory.Data;
using Microsoft.EntityFrameworkCore;
using DotnetInventory.DTOs;

namespace DotnetInventory.Services;

public class InventoryService : IInventoryService
{
    private readonly InventoryDbContext _context;

    public InventoryService(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Product> AddProductAsync(CreateProductRequest request)
    {
        var product = new Product(
            Guid.NewGuid(), 
            request.Name, 
            request.Price, 
            request.Quantity
        );

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<PagedResult<Product>> GetAllProductsAsync(ProductFilter filter)
    {
        var query = _context.Products.AsQueryable();
        // Apply Filters
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            query = query.Where(p => p.Name.Contains(filter.Name));
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);
        }

        // Calculate Total Count before pagination
        var totalCount = await query.CountAsync();

        // Apply Pagination
        // Ensure valid page numbers/sizes
        var page = filter.PageNumber < 1 ? 1 : filter.PageNumber;
        var pageSize = filter.PageSize < 1 ? 10 : filter.PageSize;

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Product>(items, totalCount, page, pageSize);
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