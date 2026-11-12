namespace LibraryServer.Models;

public class UserInventory
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int ShopItemId { get; set; }
    public ShopItem Item { get; set; } = null!;
    public bool IsEquipped { get; set; } = false; 
    public DateTime AcquiredAt { get; set; } = DateTime.UtcNow;
}