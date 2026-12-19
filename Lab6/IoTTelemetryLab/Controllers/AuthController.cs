using FluentValidation;
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Security;
using IoTTelemetryLab.Services;
using IoTTelemetryLab.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace IoTTelemetryLab.Controllers;
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController(IUserRepository repo, IPasswordHasher<AppUser> hasher,
    ITokenService tokens, IValidator<RegisterRequest> validator, ILogger<AuthController> logger) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request, CancellationToken ct)
    {
        var result = await validator.ValidateAsync(request, ct);
        if (!result.IsValid) { result.AddTo(ModelState); return ValidationProblem(ModelState); }
        var name = request.UserName!.ToLowerInvariant();
        if (await repo.FindAsync(name, ct) is not null) return Problem(statusCode: 409, detail: "Username already exists.");
        var user = new AppUser { UserName = name, Role = Roles.User };
        user.PasswordHash = hasher.HashPassword(user, request.Password!);
        await repo.AddAsync(user, ct);
        logger.LogInformation("Registered {UserId}", user.Id);
        return StatusCode(201, new UserResponse(user.Id, user.UserName, user.Role));
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var user = await repo.FindAsync(request.UserName.Trim().ToLowerInvariant(), ct);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            logger.LogWarning("Failed login; TraceId: {TraceId}", HttpContext.TraceIdentifier);
            return Unauthorized();
        }
        logger.LogInformation("Login success for {UserId}", user.Id);
        return tokens.Issue(user);
    }
}
