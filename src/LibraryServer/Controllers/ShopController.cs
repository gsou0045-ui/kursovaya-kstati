using LibraryServer.Data;
using LibraryServer.Models;
using LibraryServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryServer.Controllers;

[ApiController]
[Route("api/shop")]
[Authorize] 
public class ShopController : ControllerBase
{
    private readonly LibraryDbContext _db;
    public ShopController(LibraryDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetShop()
    {
        int userId = CurrentUser.GetId(HttpContext);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        var items = await _db.ShopItems.ToListAsync();
        var userInventory = await _db.UserInventories
            .Where(ui => ui.UserId == userId)
            .Select(ui => ui.ShopItemId)
            .ToListAsync();

        var result = items.Select(i => new
        {
            i.Id, i.Name, i.Description, i.Price, i.Type, i.Rarity, i.Category, i.VisualValue,
            IsOwned = userInventory.Contains(i.Id)
        });

        return Ok(new { points = user.Points, items = result });
    }

    [HttpPost("open-chest/{itemId}")]
    public async Task<IActionResult> OpenChest(int itemId)
    {
        int userId = CurrentUser.GetId(HttpContext);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        var chest = await _db.ShopItems.FindAsync(itemId);
        if (chest == null || chest.Type != "LootBox") return BadRequest(new { error = "Это не сундук" });
        if (user.Points < chest.Price) return BadRequest(new { error = "Недостаточно Нейро-Люменов" });

        user.Points -= chest.Price;

        string targetRarity = "Common";
        int roll = Random.Shared.Next(100);

        if (chest.Rarity == "Common") targetRarity = roll < 80 ? "Common" : "Rare";
        else if (chest.Rarity == "Rare") targetRarity = roll < 60 ? "Rare" : "Exotic";
        else if (chest.Rarity == "Exotic") targetRarity = roll < 70 ? "Exotic" : "Anomalous";

        var possibleDrops = await _db.ShopItems
            .Where(i => i.Type == "Specimen" && i.Rarity == targetRarity)
            .ToListAsync();

        if (!possibleDrops.Any()) return StatusCode(500, new { error = "Нет существ такой редкости" });

        var drop = possibleDrops[Random.Shared.Next(possibleDrops.Count)];

        var inventoryItem = new UserInventory { UserId = userId, ShopItemId = drop.Id, IsEquipped = false, AcquiredAt = DateTime.UtcNow };
        _db.UserInventories.Add(inventoryItem);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Вы открыли сундук и получили: {drop.Name}", item = new { drop.Id, drop.Name, drop.Description, drop.Rarity, drop.VisualValue }, remainingPoints = user.Points });
    }

    [HttpGet("inventory")]
    public async Task<IActionResult> GetInventory()
    {
        int userId = CurrentUser.GetId(HttpContext);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        var inventory = await _db.UserInventories
            .Where(ui => ui.UserId == userId)
            .Include(ui => ui.Item)
            .OrderByDescending(ui => ui.AcquiredAt)
            .Select(ui => new {
                ui.Id, ui.Item.Name, ui.Item.Description, ui.Item.Rarity, ui.Item.VisualValue, ui.Item.Category, ui.IsEquipped
            }).ToListAsync();

        return Ok(new { points = user.Points, inventory });
    }

    [HttpPatch("equip/{inventoryId}")]
    public async Task<IActionResult> EquipSpecimen(int inventoryId)
    {
        int userId = CurrentUser.GetId(HttpContext);
        var item = await _db.UserInventories.Include(ui => ui.Item).FirstOrDefaultAsync(ui => ui.Id == inventoryId && ui.UserId == userId);
        
        if (item == null) return NotFound(new { error = "Предмет не найден" });
        if (item.Item.Type != "Specimen") return BadRequest(new { error = "Это не существо" });
        if (item.IsEquipped) return BadRequest(new { error = "Существо уже выпущено" });

        var equippedCount = await _db.UserInventories.CountAsync(ui => ui.UserId == userId && ui.IsEquipped);
        if (equippedCount >= 5) return BadRequest(new { error = "Максимум 5 существ" });

        item.IsEquipped = true;
        await _db.SaveChangesAsync();
        return Ok(new { message = $"{item.Item.Name} выпущен!" });
    }

    [HttpPatch("unequip/{inventoryId}")]
    public async Task<IActionResult> UnequipSpecimen(int inventoryId)
    {
        int userId = CurrentUser.GetId(HttpContext);
        var item = await _db.UserInventories.FirstOrDefaultAsync(ui => ui.Id == inventoryId && ui.UserId == userId);
        
        if (item == null) return NotFound(new { error = "Предмет не найден" });
        if (!item.IsEquipped) return BadRequest(new { error = "Существо и так не в аквариуме" });

        item.IsEquipped = false;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Существо убрано" });
    }

    [HttpPost("unequip-all")]
    public async Task<IActionResult> UnequipAll()
    {
        int userId = CurrentUser.GetId(HttpContext);
        var items = await _db.UserInventories.Where(ui => ui.UserId == userId && ui.IsEquipped).ToListAsync();
        foreach (var item in items) item.IsEquipped = false;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Аквариум очищен, все существа в инвентаре." });
    }

    [HttpPost("click-pulse")]
    public async Task<IActionResult> ClickPulse()
    {
        int userId = CurrentUser.GetId(HttpContext);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        var equippedCount = await _db.UserInventories.CountAsync(ui => ui.UserId == userId && ui.IsEquipped);
        int clickGain = 1 + equippedCount;
        user.Points += clickGain;
        await _db.SaveChangesAsync();
        return Ok(new { points = user.Points, gained = clickGain });
    }

    [HttpPost("neuron-pop")]
    public async Task<IActionResult> NeuronPop([FromBody] NeuronPopRequest req)
    {
        int userId = CurrentUser.GetId(HttpContext);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        int pointsToAdd = 0;
        if (req.NodeType == "blue")
        {
            if (req.Rarity == "Common") pointsToAdd = 5;
            else if (req.Rarity == "Exotic") pointsToAdd = 15;
        }
        else if (req.NodeType == "red")
        {
            if (req.Rarity == "Anomalous") pointsToAdd = 30;
        }

        user.Points += pointsToAdd;
        await _db.SaveChangesAsync();

        return Ok(new { points = user.Points, gained = pointsToAdd });
    }

    // ИСПРАВЛЕНО: Добавлен [AllowAnonymous], чтобы биржа работала даже без токена
    [HttpGet("market")]
    [AllowAnonymous]
    public IActionResult GetMarketPrices()
    {
        var categories = new[] { "Flora", "Bottom-dweller", "Pelagic", "Anomaly" };
        var result = new List<object>();
        long timeBlock = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
        
        foreach (var cat in categories)
        {
            int hash = cat.GetHashCode() ^ timeBlock.GetHashCode();
            int pct = (int)(Math.Abs(hash) % 61) - 30;
            result.Add(new { Category = cat, ChangePercent = pct, CurrentMultiplier = 1.0 + (pct / 100.0), BasePrice = 100 });
        }
        return Ok(result);
    }

    [HttpPost("sell/{inventoryId}")]
    public async Task<IActionResult> SellSpecimen(int inventoryId)
    {
        int userId = CurrentUser.GetId(HttpContext);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        var item = await _db.UserInventories.Include(ui => ui.Item).FirstOrDefaultAsync(ui => ui.Id == inventoryId && ui.UserId == userId);
        if (item == null) return NotFound();
        if (item.IsEquipped) return BadRequest(new { error = "Сначала уберите из аквариума!" });

        long timeBlock = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
        int hash = item.Item.Category.GetHashCode() ^ timeBlock.GetHashCode();
        int pct = (int)(Math.Abs(hash) % 61) - 30;
        double multiplier = 1.0 + (pct / 100.0);

        int basePrice = item.Item.Rarity switch
        {
            "Common" => 40, "Rare" => 120, "Exotic" => 350, "Anomalous" => 900, _ => 50
        };

        int sellPrice = Math.Max(10, (int)(basePrice * multiplier));
        user.Points += sellPrice;
        _db.UserInventories.Remove(item);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Вы продали {item.Item.Name} за {sellPrice} Нейро-Люменов!", points = user.Points });
    }
}

public class NeuronPopRequest
{
    public string Rarity { get; set; } = "Common";
    public string NodeType { get; set; } = "blue"; 
}