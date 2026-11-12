using LibraryServer.Data;
using LibraryServer.Dtos;
using LibraryServer.Models;
using LibraryServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryServer.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _db;
    public BooksController(LibraryDbContext db) => _db = db;

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<object>> List(
        [FromQuery] string? author, 
        [FromQuery] string? title,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 8)
    {
        var q = _db.Books.AsQueryable();
        if (!string.IsNullOrWhiteSpace(author))
            q = q.Where(b => b.Author.Contains(author));
        if (!string.IsNullOrWhiteSpace(title))
            q = q.Where(b => b.Title.Contains(title));

        var totalCount = await q.CountAsync();
        
        var items = await q
            .OrderBy(b => b.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookListItemDto(
                b.Id, b.Title, b.Author, b.ISBN, b.Year,
                b.Copies.Count,
                b.Copies.Count(c => c.Status == CopyStatus.Available),
                b.CoverImageUrl, b.InternationalTitle, b.AverageRating, b.BorrowCount,
                b.Description))
            .ToListAsync();

        var globalTotalBooks = await _db.Books.CountAsync();
        var globalTotalAvailable = await _db.BookCopies.CountAsync(c => c.Status == CopyStatus.Available);

        return Ok(new { 
            totalCount = totalCount, 
            page = page, 
            pageSize = pageSize, 
            items = items,
            globalTotalBooks = globalTotalBooks,
            globalTotalAvailable = globalTotalAvailable
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDetailsDto>> Get(int id)
    {
        var book = await _db.Books.Include(b => b.Copies).FirstOrDefaultAsync(b => b.Id == id);
        if (book is null) return NotFound(new { error = "Книга не найдена" });

        return Ok(new BookDetailsDto(
            book.Id, book.Title, book.Author, book.ISBN, book.Year, book.Description,
            book.Copies.Select(c => new CopyDto(
                c.Id, c.InventoryNumber, c.Status.ToString(),
                c.ReservedForUserId, c.ReservedUntil)).ToList(),
            book.CoverImageUrl, book.InternationalTitle, book.ExternalLink, book.AverageRating, book.BorrowCount));
    }

    [HttpPost]
    public async Task<ActionResult<BookDetailsDto>> Create(BookCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Author))
            return BadRequest(new { error = "Title и Author обязательны" });

        if (!string.IsNullOrWhiteSpace(dto.ISBN) &&
            await _db.Books.AnyAsync(b => b.ISBN == dto.ISBN))
            return BadRequest(new { error = "Книга с таким ISBN уже есть" });

        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            ISBN = string.IsNullOrWhiteSpace(dto.ISBN) ? null : dto.ISBN,
            Year = dto.Year,
            Description = dto.Description,
            CoverImageUrl = dto.CoverImageUrl,
            InternationalTitle = dto.InternationalTitle,
            ExternalLink = dto.ExternalLink
        };
        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        _db.History.Add(new History
        {
            UserId = CurrentUser.GetId(HttpContext),
            ActionType = ActionType.BookAdd,
            EntityId = book.Id,
            Details = $"Добавлена книга \"{book.Title}\""
        });
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = book.Id },
            new BookDetailsDto(book.Id, book.Title, book.Author, book.ISBN, book.Year,
                book.Description, new(), book.CoverImageUrl, book.InternationalTitle, book.ExternalLink, book.AverageRating, book.BorrowCount));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookDetailsDto>> Update(int id, BookUpdateDto dto)
    {
        var book = await _db.Books.Include(b => b.Copies).FirstOrDefaultAsync(b => b.Id == id);
        if (book is null) return NotFound(new { error = "Книга не найдена" });

        if (!string.IsNullOrWhiteSpace(dto.ISBN) &&
            await _db.Books.AnyAsync(b => b.ISBN == dto.ISBN && b.Id != id))
            return BadRequest(new { error = "ISBN занят другой книгой" });

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.ISBN = string.IsNullOrWhiteSpace(dto.ISBN) ? null : dto.ISBN;
        book.Year = dto.Year;
        book.Description = dto.Description;
        book.CoverImageUrl = dto.CoverImageUrl;
        book.InternationalTitle = dto.InternationalTitle;
        book.ExternalLink = dto.ExternalLink;

        _db.History.Add(new History
        {
            UserId = CurrentUser.GetId(HttpContext),
            ActionType = ActionType.BookUpdate,
            EntityId = book.Id,
            Details = $"Обновлена книга \"{book.Title}\""
        });
        await _db.SaveChangesAsync();

        return Ok(new BookDetailsDto(
            book.Id, book.Title, book.Author, book.ISBN, book.Year, book.Description,
            book.Copies.Select(c => new CopyDto(c.Id, c.InventoryNumber, c.Status.ToString(),
                c.ReservedForUserId, c.ReservedUntil)).ToList(),
            book.CoverImageUrl, book.InternationalTitle, book.ExternalLink, book.AverageRating, book.BorrowCount));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books
            .Include(b => b.Copies)
            .Include(b => b.Holds)
            .FirstOrDefaultAsync(b => b.Id == id);
            
        if (book is null) return NotFound(new { error = "Книга не найдена" });

        var activeBorrows = await _db.Borrows.Where(br => br.Copy.BookId == id && br.ReturnedAt == null).AnyAsync();
        if (activeBorrows) return BadRequest(new { error = "Нельзя удалить книгу с активными выдачами" });

        if (book.Copies.Any(c => c.Status == CopyStatus.Reserved))
            return BadRequest(new { error = "Нельзя удалить книгу с активными резервами" });

        if (book.Holds.Any())
            return BadRequest(new { error = "Нельзя удалить книгу с активной очередью" });

        book.IsDeleted = true;

        _db.History.Add(new History
        {
            UserId = CurrentUser.GetId(HttpContext),
            ActionType = ActionType.BookDelete,
            EntityId = book.Id,
            Details = $"Удалена книга \"{book.Title}\""
        });
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id:int}/restore")]
    public async Task<IActionResult> Restore(int id)
    {
        var book = await _db.Books.IgnoreQueryFilters().FirstOrDefaultAsync(b => b.Id == id);
        
        if (book is null) return NotFound(new { error = "Книга не найдена" });
        if (!book.IsDeleted) return BadRequest(new { error = "Книга не удалена" });

        book.IsDeleted = false;

        _db.History.Add(new History
        {
            UserId = CurrentUser.GetId(HttpContext),
            ActionType = ActionType.BookAdd,
            EntityId = book.Id,
            Details = $"Восстановлена книга \"{book.Title}\""
        });
        await _db.SaveChangesAsync();
        return Ok(new { message = "Книга восстановлена" });
    }

    [HttpPost("{id:int}/rate")]
    public async Task<IActionResult> Rate(int id, [FromBody] RateDto dto)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null) return NotFound(new { error = "Книга не найдена" });

        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest(new { error = "Оценка должна быть от 1 до 5" });

        double newAverage = ((book.AverageRating * book.RatingCount) + dto.Rating) / (book.RatingCount + 1);
        book.AverageRating = Math.Round(newAverage, 1);
        book.RatingCount++;

        await _db.SaveChangesAsync();
        return Ok(new { averageRating = book.AverageRating, ratingCount = book.RatingCount });
    }
}