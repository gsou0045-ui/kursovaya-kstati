using LibraryServer.Data;
using LibraryServer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryServer.Controllers;

[ApiController]
[Route("api/stats")]
[Authorize(Roles = "Admin")] // <--- ТЕПЕРЬ ЗДЕСЬ СТРОГАЯ ПРОВЕРКА ТОКЕНА И РОЛИ
public class StatsController : ControllerBase
{
    private readonly LibraryDbContext _db;
    public StatsController(LibraryDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetStats()
    {
        var totalBooks = await _db.Books.CountAsync();
        var totalBorrowed = await _db.BookCopies
            .Include(c => c.Book)
            .CountAsync(c => !c.Book.IsDeleted && c.Status == CopyStatus.Borrowed);
        var totalAvailable = await _db.BookCopies
            .Include(c => c.Book)
            .CountAsync(c => !c.Book.IsDeleted && c.Status == CopyStatus.Available);
        var totalUsers = await _db.Users.CountAsync(u => u.Role == UserRole.Reader);
        var totalHolds = await _db.HoldQueue.CountAsync();

        var topBooks = await _db.Books
            .OrderByDescending(b => b.BorrowCount)
            .Take(5)
            .Select(b => new { b.Title, Count = b.BorrowCount })
            .ToListAsync();

        var topReaders = await _db.Users
            .Where(u => u.Role == UserRole.Reader)
            .Select(u => new { 
                u.Username, 
                u.FullName, 
                Count = _db.Borrows.Count(br => br.UserId == u.Id) 
            })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        var sevenDaysAgo = DateTime.UtcNow.Date.AddDays(-6);
        
        var borrowsByDay = await _db.Borrows
            .Where(b => b.BorrowedAt >= sevenDaysAgo)
            .GroupBy(b => b.BorrowedAt.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync();

        var returnsByDay = await _db.Borrows
            .Where(b => b.ReturnedAt != null && b.ReturnedAt >= sevenDaysAgo)
            .GroupBy(b => b.ReturnedAt!.Value.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync();

        var trend = new List<object>();
        for (int i = 0; i < 7; i++)
        {
            var date = sevenDaysAgo.AddDays(i);
            var bCount = borrowsByDay.FirstOrDefault(x => x.Date == date)?.Count ?? 0;
            var rCount = returnsByDay.FirstOrDefault(x => x.Date == date)?.Count ?? 0;
            trend.Add(new { Date = date.ToString("dd.MM"), Count = bCount, Returns = rCount });
        }

        return Ok(new
        {
            kpi = new { totalBooks, totalBorrowed, totalAvailable, totalUsers, totalHolds },
            topBooks,
            topReaders,
            trend
        });
    }
}