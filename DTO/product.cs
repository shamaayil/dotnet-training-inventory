using System.ComponentModel.DataAnnotations;

namespace DotnetInventory.DTOs;

public record ProductResponse(Guid Id, string Name, decimal Price, int Quantity);

// Generic wrapper for paginated responses
public record PagedResult<T>(List<T> Items, int TotalCount, int PageNumber, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

// Request parameters for filtering and pagination
public record ProductFilter
{
    public string? Name { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public record CreateProductRequest(
    [Required] 
    string Name, 

    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")] 
    decimal Price, 

    [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")] 
    int Quantity
);

public record UpdatePriceRequest(
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")] 
    decimal NewPrice
);

public record UpdateQuantityRequest(
    [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")] 
    int NewQuantity
);