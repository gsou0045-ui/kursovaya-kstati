namespace LibraryWebClient.Models;

public class PointUpdate
{
    public int Points { get; set; }
}

public class ShopResponse
{
    public int Points { get; set; }
    public List<ShopItemDto> Items { get; set; } = new();
}

public class ShopItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int Price { get; set; }
    public string Type { get; set; } = "";
    public string Rarity { get; set; } = "";
    public string VisualValue { get; set; } = "";
    public bool IsOwned { get; set; }
}

public class InventoryResponse
{
    public int Points { get; set; }
    public List<InventoryItemDto> Inventory { get; set; } = new();
}

public class InventoryItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Rarity { get; set; } = "";
    public string VisualValue { get; set; } = "";
    public string Category { get; set; } = "";
    public bool IsEquipped { get; set; }
}

public class OpenChestResult
{
    public string Message { get; set; } = "";
    public ShopItemDto Item { get; set; } = new();
    public int RemainingPoints { get; set; }
}

public class MarketCategoryDto
{
    public string Category { get; set; } = "";
    public int ChangePercent { get; set; }
    public double CurrentMultiplier { get; set; }
    public int BasePrice { get; set; }
}

public class SellResult
{
    public string Message { get; set; } = "";
    public int Points { get; set; }
}