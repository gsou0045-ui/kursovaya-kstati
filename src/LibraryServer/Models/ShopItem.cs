namespace LibraryServer.Models;

public class ShopItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Price { get; set; }
    public string Type { get; set; } = string.Empty; 
    public string Rarity { get; set; } = "Common"; 
    public string Category { get; set; } = string.Empty; 
    public string VisualValue { get; set; } = string.Empty; 
}