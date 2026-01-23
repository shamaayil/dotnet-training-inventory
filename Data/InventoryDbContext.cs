using Microsoft.EntityFrameworkCore;
using DotnetInventory.Domain;

namespace DotnetInventory.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<User> Users { get; set; }

}