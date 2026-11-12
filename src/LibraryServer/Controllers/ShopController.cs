using LibraryServer.Data;
using LibraryServer.Models;
using LibraryServer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryServer.Controllers;

[ApiController]
[Route("api/shop")]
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
            i.Id,
            i.Name,
            i.Description,
            i.Price,
            i.Type,
            i.Rarity,
            i.Category,
            i.VisualValue,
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
        if (chest == null || chest.Type != "LootBox")
            return BadRequest(new { error = "Это не сундук" });

        if (user.Points < chest.Price)
            return BadRequest(new { error = "Недостаточно Био-Люменов" });

        user.Points -= chest.Price;

        string targetRarity = "Common";
        int roll = new Random().Next(100);

        if (chest.Name == "Data Packet") targetRarity = roll < 80 ? "Common" : "Rare";
        else if (chest.Name == "Memory Cache") targetRarity = roll < 60 ? "Rare" : "Exotic";
        else if (chest.Name == "Root Access") targetRarity = roll < 70 ? "Exotic" : "Anomalous";

        var possibleDrops = await _db.ShopItems
            .Where(i => i.Type == "Specimen" && i.Rarity == targetRarity)
            .ToListAsync();

        if (!possibleDrops.Any())
            return StatusCode(500, new { error = "В базе нет существ такой редкости" });

        var drop = possibleDrops[new Random().Next(possibleDrops.Count)];

        var inventoryItem = new UserInventory
        {
            UserId = userId,
            ShopItemId = drop.Id,
            IsEquipped = false,
            AcquiredAt = DateTime.UtcNow
        };
        _db.UserInventories.Add(inventoryItem);
        
        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = $"Вы открыли сундук и получили: {drop.Name}",
            item = new { drop.Id, drop.Name, drop.Description, drop.Rarity, drop.VisualValue },
            remainingPoints = user.Points
        });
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
            .Select(ui => new
            {
                ui.Id,
                ui.Item.Name,
                ui.Item.Description,
                ui.Item.Rarity,
                ui.Item.VisualValue,
                ui.Item.Category,
                ui.IsEquipped
            })
            .ToListAsync();

        return Ok(new { points = user.Points, inventory });
    }

    [HttpPatch("equip/{inventoryId}")]
    public async Task<IActionResult> EquipSpecimen(int inventoryId)
    {
        int userId = CurrentUser.GetId(HttpContext);
        
        var item = await _db.UserInventories
            .Include(ui => ui.Item)
            .FirstOrDefaultAsync(ui => ui.Id == inventoryId && ui.UserId == userId);

        if (item == null) return NotFound(new { error = "Предмет не найден" });
        if (item.Item.Type != "Specimen") return BadRequest(new { error = "Можно выпускать только существ" });
        if (item.IsEquipped) return BadRequest(new { error = "Уже в аквариуме" });

        var equippedCount = await _db.UserInventories
            .CountAsync(ui => ui.UserId == userId && ui.IsEquipped);

        if (equippedCount >= 5) return BadRequest(new { error = "Максимум 5 существ" });

        item.IsEquipped = true;
        await _db.SaveChangesAsync();

        return Ok(new { message = $"{item.Item.Name} выпущен!" });
    }

    [HttpPatch("unequip/{inventoryId}")]
    public async Task<IActionResult> UnequipSpecimen(int inventoryId)
    {
        int userId = CurrentUser.GetId(HttpContext);
        var item = await _db.UserInventories
            .FirstOrDefaultAsync(ui => ui.Id == inventoryId && ui.UserId == userId);

        if (item == null) return NotFound(new { error = "Предмет не найден" });
        item.IsEquipped = false;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Существо убрано" });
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
    public async Task<IActionResult> NeuronPop()
    {
        int userId = CurrentUser.GetId(HttpContext);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        user.Points += 5; 
        await _db.SaveChangesAsync();

        return Ok(new { points = user.Points });
    }

    // --- БИРЖА (CORAL EXCHANGE) ---
    
    [HttpGet("market")]
    public IActionResult GetMarketPrices()
    {
        var categories = new[] { "Flora", "Bottom-dweller", "Pelagic", "Anomaly" };
        var result = new List<object>();

        // Вычисляем текущий временной блок (каждые 30 секунд)
        long timeBlock = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
        
        foreach (var cat in categories)
        {
            // Детерминированный "рандом" на основе времени и категории
            int hash = cat.GetHashCode() ^ timeBlock.GetHashCode();
            int pct = (int)(Math.Abs(hash) % 61) - 30; // от -30% до +30%
            
            // Базовая цена за предмет этой категории (в среднем)
            int basePrice = 100;
            
            result.Add(new
            {
                Category = cat,
                ChangePercent = pct,
                CurrentMultiplier = 1.0 + (pct / 100.0),
                BasePrice = basePrice
            });
        }

        return Ok(result);
    }

    [HttpPost("sell/{inventoryId}")]
    public async Task<IActionResult> SellSpecimen(int inventoryId)
    {
        int userId = CurrentUser.GetId(HttpContext);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        var item = await _db.UserInventories
            .Include(ui => ui.Item)
            .FirstOrDefaultAsync(ui => ui.Id == inventoryId && ui.UserId == userId);

        if (item == null) return NotFound(new { error = "Предмет не найден" });
        if (item.IsEquipped) return BadRequest(new { error = "Нельзя продать существо, которое плавает в аквариуме. Сначала уберите его." });

        // Вычисляем цену продажи
        long timeBlock = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;
        int hash = item.Item.Category.GetHashCode() ^ timeBlock.GetHashCode();
        int pct = (int)(Math.Abs(hash) % 61) - 30;
        double multiplier = 1.0 + (pct / 100.0);

        int basePrice = item.Item.Rarity switch
        {
            "Common" => 40,
            "Rare" => 120,
            "Exotic" => 350,
            "Anomalous" => 900,
            _ => 50
        };

        int sellPrice = (int)(basePrice * multiplier);
        if (sellPrice < 10) sellPrice = 10; // Минимальная цена

        user.Points += sellPrice;
        _db.UserInventories.Remove(item);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Вы продали {item.Item.Name} за {sellPrice} Нейро-Люменов!", points = user.Points });
    }
}