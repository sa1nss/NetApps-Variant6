using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
namespace IoTTelemetryLab.Services;
public interface ITokenService { LoginResponse Issue(AppUser user); }
public class TokenService(IOptions<JwtSettings> options) : ITokenService
{
    public LoginResponse Issue(AppUser user)
    {
        var jwt = options.Value;
        var now = DateTime.UtcNow;
        var expiry = now.AddMinutes(jwt.ExpiresMinutes);
        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()), new("name", user.UserName),
            new("role", user.Role), new("jti", Guid.NewGuid().ToString())
        };
        foreach (var pipe in user.Scope.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            claims.Add(new Claim("pipe", pipe));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
        var token = new JwtSecurityToken(jwt.Issuer, jwt.Audience, claims, now, expiry,
            new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token), expiry, user.UserName, user.Role);
    }
}
