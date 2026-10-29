using LibraryServer.Data;
using LibraryServer.Dtos;
using LibraryServer.Models;
using LibraryServer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryServer.Controllers;
[ApiController]
[Route("api/borrows")]
public class BorrowsController : ControllerBase
{
    private readonly LibraryDbContext _db;
    public BorrowsController(LibraryDbContext db) => _db = db;
    // POST /api/borrows  { "copyId": 1 }
    [HttpPost]
    public async Task<ActionResult<BorrowDto>> Borrow(BorrowCreateDto dto)
    {
        int userId = CurrentUser.GetId(HttpContext);
        await using var tx = await _db.Database.BeginTransactionAsync();
        var copy = await _db.BookCopies
            .Include(c => c.Book)
            .FirstOrDefaultAsync(c => c.Id == dto.CopyId);
        if (copy is null)
            return NotFound(new {error = "Экземпляр не найден"});
        if (copy.Status == CopyStatus.Borrowed)
            return Conflict(new {error = "Экземпляр только что занят"});
        if (copy.Status == CopyStatus.Reserved)
        {
            if (copy.ReservedForUserId != userId)
                return Conflict(new {error = "Экземпляр зарезервирован за другим читателем"});
            if (copy.ReservedUntil.HasValue && copy.ReservedUntil.Value < DateTime.UtcNow)
                return Conflict(new {error = "Срок резерва истёк"});
        }
        if (copy.Status == CopyStatus.Damaged)
            return Conflict(new {error = "Экземпляр повреждён и недоступен"});
        if (copy.Status != CopyStatus.Available && copy.Status != CopyStatus.Reserved)
            return Conflict(new {error = "Экземпляр недоступен"});
        copy.Status = CopyStatus.Borrowed;
        copy.Book.BorrowCount++;
        copy.ReservedForUserId = null;
        copy.ReservedUntil = null;
        var borrow = new Borrow
        {
            CopyId = copy.Id,
            UserId = userId,
            BorrowedAt = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(14)
        };
        _db.Borrows.Add(borrow);
        _db.History.Add(new History
        {
            UserId = userId,
            ActionType = ActionType.Borrow,
            Details = $"Взял книгу \"{copy.Book.Title}\""
        });
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
        return CreatedAtAction(nameof(GetMy), null, new BorrowDto(
            borrow.Id, copy.Id, copy.InventoryNumber, copy.BookId, copy.Book.Title,
            borrow.BorrowedAt, borrow.DueDate, borrow.ReturnedAt));
    }
    // GET /api/borrows/my
    [HttpGet("my")]
    public async Task<ActionResult<List<BorrowDto>>> GetMy()
    {
        int userId = CurrentUser.GetId(HttpContext);
        var items = await _db.Borrows
            .Where(b => b.UserId == userId && b.ReturnedAt == null)
            .Include(b => b.Copy).ThenInclude(c => c.Book)
            .OrderBy(b => b.DueDate)
            .Select(b => new BorrowDto(
                b.Id, b.CopyId, b.Copy.InventoryNumber, b.Copy.BookId, b.Copy.Book.Title,
                b.BorrowedAt, b.DueDate, b.ReturnedAt))
            .ToListAsync();
        return Ok(items);
    }
    // PATCH /api/borrows/{id}/return
    [HttpPatch("{id:int}/return")]
    public async Task<ActionResult<ReturnResultDto>> Return(int id)
    {
        int userId = CurrentUser.GetId(HttpContext);
        await using var tx = await _db.Database.BeginTransactionAsync();
        var borrow = await _db.Borrows
            .Include(b => b.Copy).ThenInclude(c => c.Book)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (borrow is null)
            return NotFound(new {error = "Запись о выдаче не найдена"});
        if (borrow.UserId != userId)
            return Forbid();
        if (borrow.ReturnedAt != null)
            return BadRequest(new {error = "Книга уже возвращена"});
        var now = DateTime.UtcNow;
        borrow.ReturnedAt = now;
        borrow.Copy.Status = CopyStatus.Available;
        borrow.Copy.ReservedForUserId = null;
        borrow.Copy.ReservedUntil = null;
        _db.History.Add(new History
        {
            UserId = userId,
            ActionType = ActionType.Return,
            Details = $"Вернул книгу \"{borrow.Copy.Book.Title}\""
        });
        string? nextReservedFor = null;
        var nextHold = await _db.HoldQueue
            .Where(h => h.BookId == borrow.Copy.BookId)
            .OrderBy(h => h.OrderNumber)
            .Include(h => h.User)
            .FirstOrDefaultAsync();
        if (nextHold is not null)
        {
            borrow.Copy.Status = CopyStatus.Reserved;
            borrow.Copy.ReservedForUserId = nextHold.UserId;
            borrow.Copy.ReservedUntil = now.AddHours(48);
            nextReservedFor = nextHold.User.Username;
            _db.HoldQueue.Remove(nextHold);
            _db.History.Add(new History
            {
                UserId = nextHold.UserId,
                ActionType = ActionType.HoldRemove,
                Details = $"Резерв автоматически активирован для книги \"{borrow.Copy.Book.Title}\""
            });
        }
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(new ReturnResultDto(borrow.Id, now, nextReservedFor));
    }
}