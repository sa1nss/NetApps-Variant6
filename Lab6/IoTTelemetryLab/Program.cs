using IoTTelemetryLab.Data;
using IoTTelemetryLab.Middleware;
using IoTTelemetryLab.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Text;
using FluentValidation;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Security;
using IoTTelemetryLab.Services;
using IoTTelemetryLab.Validation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var csb = new SqliteConnectionStringBuilder(builder.Configuration.GetConnectionString("Default"));
csb.DataSource = Path.Combine(AppContext.BaseDirectory, csb.DataSource);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(csb.ConnectionString)
    .LogTo(SqlCommandCounter.OnLog, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information));
builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();
builder.Services.Configure<TelemetrySettings>(builder.Configuration.GetSection("Telemetry"));
builder.Services.AddControllers();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateReadingRequestValidator>();
builder.Services.AddProblemDetails(o =>
    o.CustomizeProblemDetails = c => c.ProblemDetails.Extensions["traceId"] = c.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()!;
if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
    throw new InvalidOperationException("Set Jwt__Key to a random secret of at least 32 bytes.");
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = jwt.Issuer,
        ValidateAudience = true, ValidAudience = jwt.Audience,
        ValidateLifetime = true, ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
        ClockSkew = TimeSpan.FromSeconds(30), NameClaimType = "name", RoleClaimType = "role"
    };
});
builder.Services.AddAuthorization(o => o.AddPolicy("CanWriteReadings", p =>
    p.RequireAuthenticatedUser().RequireAssertion(c => c.User.IsInRole(Roles.Admin) || c.User.HasClaim(x => x.Type == "pipe"))));

var app = builder.Build();
await DbInitializer.InitializeAsync(app.Services);

app.UseMiddleware<RequestTimingMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
if (app.Environment.IsDevelopment())
    app.MapGet("/api/diagnostics/error", (Func<IResult>)(() => throw new InvalidOperationException("Test error"))).RequireAuthorization(p => p.RequireRole(Roles.Admin));
app.Run();
