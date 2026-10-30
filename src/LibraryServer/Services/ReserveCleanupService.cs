using LibraryServer.Data;
using LibraryServer.Models;
using Microsoft.EntityFrameworkCore;
namespace LibraryServer.Services;
public class ReserveCleanupService : BackgroundService
{
    private readonly IServiceProvider _services;
    public ReserveCleanupService(IServiceProvider services)
    {
        _services = services;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
                var now = DateTime.UtcNow;
                var expired = await db.BookCopies
                    .Where(c => c.Status == CopyStatus.Reserved && c.ReservedUntil < now)
                    .ToListAsync();
                foreach (var copy in expired)
                {
                    copy.ReservedForUserId = null;
                    copy.ReservedUntil = null;
                    copy.Status = CopyStatus.Available;
                    var nextHold = await db.HoldQueue
                        .Where(h => h.BookId == copy.BookId)
                        .OrderBy(h => h.OrderNumber)
                        .Include(h => h.User)
                        .FirstOrDefaultAsync();
                    if (nextHold != null)
                    {
                        copy.Status = CopyStatus.Reserved;
                        copy.ReservedForUserId = nextHold.UserId;
                        copy.ReservedUntil = now.AddHours(48);
                        db.HoldQueue.Remove(nextHold);
                    }
                }
                if (expired.Any())
                {
                    await db.SaveChangesAsync();
                }
            }
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}