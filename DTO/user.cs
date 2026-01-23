using System.ComponentModel.DataAnnotations;

public record RegisterRequest(
    [Required] string Username, 
    [Required] string Password,
    string Role = "User" // Optional, default to User
);

public record LoginRequest(
    [Required] 
    string Username, 
    
    [Required] 
    string Password
);

public record AuthResponse(string Token, string Role);