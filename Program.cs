using DotnetInventory.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register Inventory Service as Singleton (Since we are using an in-memory List)
// If we used a DB (Scoped), but for List<T> persistence across requests, we need Singleton.
builder.Services.AddSingleton<IInventoryService, InventoryService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();