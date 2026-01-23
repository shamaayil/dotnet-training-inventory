using System.ComponentModel.DataAnnotations;

namespace DotnetInventory.DTOs;

public record ProductResponse(Guid Id, string Name, decimal Price, int Quantity);

public record CreateProductRequest(
    [Required] string Name, 
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")] decimal Price, 
    [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")] int Quantity
);

public record UpdatePriceRequest(
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")] 
    decimal NewPrice
);

public record UpdateQuantityRequest(
    [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative")] 
    int NewQuantity
);