namespace Application.DTOs.Auth;

public record RegisterRequestDto(string Email, string FullName, string Password);

public record LoginRequestDto(string Email, string Password);

public record AuthResponseDto(string Token, Guid UserId, string Email, string FullName, string Role);
