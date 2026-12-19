using IoTTelemetryLab.Data;
using IoTTelemetryLab.Middleware;
using IoTTelemetryLab.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var csb = new SqliteConnectionStringBuilder(builder.Configuration.GetConnectionString("Default"));
csb.DataSource = Path.Combine(AppContext.BaseDirectory, csb.DataSource);
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(csb.ConnectionString)
    .LogTo(SqlCommandCounter.OnLog, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information));
builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();
builder.Services.Configure<TelemetrySettings>(builder.Configuration.GetSection("Telemetry"));
builder.Services.AddControllers();

var app = builder.Build();
await DbInitializer.InitializeAsync(app.Services);

void AddPing() => app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path == "/ping") { await ctx.Response.WriteAsync("pong"); return; }
    await next(ctx);
});
if (builder.Configuration.GetValue<bool>("PingFirst")) AddPing();
app.UseMiddleware<RequestTimingMiddleware>();
if (!builder.Configuration.GetValue<bool>("PingFirst")) AddPing();
app.MapControllers();
app.Run();
