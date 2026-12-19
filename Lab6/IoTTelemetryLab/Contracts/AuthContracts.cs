using System.ComponentModel.DataAnnotations;
namespace IoTTelemetryLab.Contracts;
public record LoginRequest([Required] string UserName, [Required] string Password);
public record RegisterRequest(string? UserName, string? Password, string? ConfirmPassword);
public record LoginResponse(string Token, DateTime ExpiresAtUtc, string UserName, string Role);
public record UserResponse(int Id, string UserName, string Role);
