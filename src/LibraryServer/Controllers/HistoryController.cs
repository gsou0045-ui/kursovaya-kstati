using LibraryServer.Data;
using LibraryServer.Models;
using LibraryServer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryServer.Controllers;
[ApiController]
[Route("api/history")]
public class HistoryController : ControllerBase
{
    private readonly LibraryDbContext _db;
    public HistoryController(LibraryDbContext db) => _db = db;
    // GET /api/history — только свои записи
    [HttpGet]
    // [Authorize]
    public async Task<IActionResult> GetMy()
    {
        int userId = CurrentUser.GetId(HttpContext);
        var items = await _db.History
            .Where(h => h.UserId == userId)
            .OrderByDescending(h => h.Timestamp)
            .Select(h => new
            {
                h.Id,
                ActionType = h.ActionType.ToString(),
                h.Timestamp,
                h.Details
            })
            .ToListAsync();
        return Ok(items);
    }
}