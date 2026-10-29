using LibraryServer.Data;
using LibraryServer.Dtos;
using LibraryServer.Models;
using LibraryServer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryServer.Controllers;
[ApiController]
[Route("api/holds")]
public class HoldsController : ControllerBase
{
    private readonly LibraryDbContext _db;
    public HoldsController(LibraryDbContext db) => _db = db;
    // POST /api/holds  { "bookId": 1 }
    [HttpPost]
    public async Task<ActionResult<HoldCreateResultDto>> Create(HoldCreateDto dto)
    {
        int userId = CurrentUser.GetId(HttpContext);
        await using var tx = await _db.Database.BeginTransactionAsync();
        
        var book = await _db.Books.FindAsync(dto.BookId);
        if (book is null)
            return NotFound(new {error = "Книга не найдена"});
            
        var exists = await _db.HoldQueue
            .AnyAsync(h => h.UserId == userId && h.BookId == dto.BookId);
        if (exists)
            return Conflict(new { error = "Вы уже в очереди" });
            
        var freeCopy = await _db.BookCopies
            .FirstOrDefaultAsync(c => c.BookId == dto.BookId && c.Status == CopyStatus.Available);
            
        if (freeCopy is not null)
        {
            freeCopy.Status = CopyStatus.Borrowed;
            book.BorrowCount++;
            var borrow = new Borrow
            {
                CopyId = freeCopy.Id,
                UserId = userId,
                BorrowedAt = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(14)
            };
            _db.Borrows.Add(borrow);
            _db.History.Add(new History
            {
                UserId = userId,
                ActionType = ActionType.Borrow,
                Details = $"Взял книгу \"{book.Title}\" (автоматически по запросу в очередь)"
            });
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return Ok(new HoldCreateResultDto(0, 0, "Книга выдана"));
        }
        int maxOrder = await _db.HoldQueue
            .Where(h => h.BookId == dto.BookId)
            .Select(h => (int?)h.OrderNumber)
            .MaxAsync() ?? 0;
        var hold = new HoldQueue
        {
            BookId = dto.BookId,
            UserId = userId,
            OrderNumber = maxOrder + 1,
            CreatedAt = DateTime.UtcNow
        };
        _db.HoldQueue.Add(hold);
        _db.History.Add(new History
        {
            UserId = userId,
            ActionType = ActionType.HoldAdd,
            Details = $"Встал в очередь на книгу \"{book.Title}\", позиция {hold.OrderNumber}"
        });
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
        return CreatedAtAction(nameof(GetMy), null,
            new HoldCreateResultDto(hold.Id, hold.OrderNumber, null));
    }
    // GET /api/holds/my
    [HttpGet("my")]
    public async Task<ActionResult<List<HoldDto>>> GetMy()
    {
        int userId = CurrentUser.GetId(HttpContext);
        var items = await _db.HoldQueue
            .Where(h => h.UserId == userId)
            .Include(h => h.Book)
            .OrderBy(h => h.BookId).ThenBy(h => h.OrderNumber)
            .Select(h => new HoldDto(h.Id, h.BookId, h.Book.Title, h.OrderNumber, h.CreatedAt))
            .ToListAsync();
        return Ok(items);
    }
    // DELETE /api/holds/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int userId = CurrentUser.GetId(HttpContext);
        var hold = await _db.HoldQueue
            .Include(h => h.Book)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hold is null)
            return NotFound(new {error = "Запись в очереди не найдена"});
        if (hold.UserId != userId)
            return Forbid();
        _db.HoldQueue.Remove(hold);
        _db.History.Add(new History
        {
            UserId = userId,
            ActionType = ActionType.HoldRemove,
            Details = $"Вышел из очереди на книгу \"{hold.Book.Title}\""
        });
        await _db.SaveChangesAsync();
        return NoContent();
    }
    // GET /api/holds/book/{bookId} — Admin (пока без проверки роли)
    [HttpGet("book/{bookId:int}")]
    // [Authorize(Roles = "Admin")]
    public async Task<ActionResult<object>> GetByBook(int bookId)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book is null)
            return NotFound(new {error = "Книга не найдена"});
        var items = await _db.HoldQueue
            .Where(h => h.BookId == bookId)
            .Include(h => h.Book)
            .Include(h => h.User)
            .OrderBy(h => h.OrderNumber)
            .Select(h => new
            {
                h.Id,
                h.BookId,
                BookTitle = h.Book.Title,
                h.OrderNumber,
                h.CreatedAt,
                Username = h.User.Username,
                FullName = h.User.FullName
            })
            .ToListAsync();
        return Ok(items);
    }
}