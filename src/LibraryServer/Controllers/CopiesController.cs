using LibraryServer.Data;
using LibraryServer.Dtos;
using LibraryServer.Models;
using LibraryServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryServer.Controllers;
[ApiController]
[Route("api/copies")]
public class CopiesController : ControllerBase
{
    private readonly LibraryDbContext _db;
    public CopiesController(LibraryDbContext db) => _db = db;
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CopyDto>> Create([FromQuery] int bookId, CopyCreateDto dto)
    {
        var book = await _db.Books.FindAsync(bookId);
        if (book is null) return NotFound(new { error = "Книга не найдена" });
        if (string.IsNullOrWhiteSpace(dto.InventoryNumber))
            return BadRequest(new { error = "InventoryNumber обязателен" });
        if (await _db.BookCopies.AnyAsync(c => c.InventoryNumber == dto.InventoryNumber))
            return BadRequest(new { error = "Экземпляр с таким инвентарным номером уже есть" });
        var copy = new BookCopy
        {
            BookId = bookId,
            InventoryNumber = dto.InventoryNumber,
            Status = CopyStatus.Available
        };
        _db.BookCopies.Add(copy);

        _db.History.Add(new History
        {
            UserId = User.GetUserId(),
            ActionType = ActionType.CopyAdd,
            Details = $"Добавлен экземпляр {copy.InventoryNumber} для \"{book.Title}\""
        });
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = copy.Id },
            new CopyDto(copy.Id, copy.InventoryNumber, copy.Status.ToString(), null, null));
    }
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<CopyDto>> Get(int id)
    {
        var c = await _db.BookCopies.FindAsync(id);
        if (c is null) return NotFound(new { error = "Экземпляр не найден" });
        return Ok(new CopyDto(c.Id, c.InventoryNumber, c.Status.ToString(),
            c.ReservedForUserId, c.ReservedUntil));
    }
    [HttpPatch("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CopyDto>> ChangeStatus(int id, CopyStatusUpdateDto dto)
    {
        var copy = await _db.BookCopies.FindAsync(id);
        if (copy is null) return NotFound(new { error = "Экземпляр не найден" });

        if (!Enum.TryParse<CopyStatus>(dto.Status, true, out var newStatus))
            return BadRequest(new { error = "Недопустимый статус. Возможные: Available, Borrowed, Reserved, Damaged" });

        copy.Status = newStatus;
        if (newStatus != CopyStatus.Reserved)
        {
            copy.ReservedForUserId = null;
            copy.ReservedUntil = null;
        }
        _db.History.Add(new History
        {
            UserId = User.GetUserId(),
            ActionType = ActionType.CopyStatusChange,
            Details = $"Экземпляр {copy.InventoryNumber}: статус → {newStatus}"
        });
        await _db.SaveChangesAsync();
        return Ok(new CopyDto(copy.Id, copy.InventoryNumber, copy.Status.ToString(),
            copy.ReservedForUserId, copy.ReservedUntil));
    }
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var copy = await _db.BookCopies.FindAsync(id);
        if (copy is null) return NotFound(new { error = "Экземпляр не найден" });
        var hasActive = await _db.Borrows.AnyAsync(b => b.CopyId == id && b.ReturnedAt == null);
        if (hasActive)
            return BadRequest(new { error = "Нельзя удалить экземпляр с активной выдачей" });
        if (copy.Status == CopyStatus.Reserved)
            return BadRequest(new { error = "Нельзя удалить зарезервированный экземпляр" });
        _db.BookCopies.Remove(copy);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}