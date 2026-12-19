using IoTTelemetryLab.Models;
using Microsoft.EntityFrameworkCore;
namespace IoTTelemetryLab.Data;
public interface IUserRepository
{
    Task<AppUser?> FindAsync(string name, CancellationToken ct = default);
    Task AddAsync(AppUser user, CancellationToken ct = default);
}
public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<AppUser?> FindAsync(string name, CancellationToken ct = default) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == name, ct);
    public async Task AddAsync(AppUser user, CancellationToken ct = default)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
    }
}
