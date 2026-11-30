namespace Api.Modules.Auth.Application.Dtos;


public record AuthResponse(
    string Token, 
    DateTime Expiration
);