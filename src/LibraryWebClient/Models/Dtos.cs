namespace LibraryWebClient.Models;

public class BookListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? InternationalTitle { get; set; }
    public double AverageRating { get; set; }
    public int BorrowCount { get; set; }
    public string? Description { get; set; }
}

public class BookFullData
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string? Isbn { get; set; }
    public int? Year { get; set; }
    public string? Description { get; set; }
    public List<CopyInfo> Copies { get; set; } = new(); 
    public string? CoverImageUrl { get; set; }
    public string? InternationalTitle { get; set; }
    public string? ExternalLink { get; set; }
    public double AverageRating { get; set; }
    public int BorrowCount { get; set; }
}

public class CopyInfo
{
    public int Id { get; set; }
    public string InventoryNumber { get; set; } = "";
    public string Status { get; set; } = "";
}

public class PagedResult<T>
{
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public List<T> Items { get; set; } = new();
    public int GlobalTotalBooks { get; set; }
    public int GlobalTotalAvailable { get; set; }
}

public class BorrowInfo
{
    public int Id { get; set; }
    public string BookTitle { get; set; } = "";
    public string InventoryNumber { get; set; } = "";
    public DateTime DueDate { get; set; }
}

public class HoldInfo
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = "";
    public int OrderNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class HistoryEntry
{
    public int Id { get; set; }
    public string ActionType { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public string? Details { get; set; }
    public int? EntityId { get; set; }
}

public class AdminHoldInfo
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = "";
    public int OrderNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
}
public class StatsResponse
{
    public KpiData Kpi { get; set; } = new();
    public List<TopBookDto> TopBooks { get; set; } = new();
    public List<TopReaderDto> TopReaders { get; set; } = new();
    public List<TrendPointDto> Trend { get; set; } = new();
}

public class KpiData
{
    public int TotalBooks { get; set; }
    public int TotalBorrowed { get; set; }
    public int TotalAvailable { get; set; }
    public int TotalUsers { get; set; }
    public int TotalHolds { get; set; }
}

public class TopBookDto
{
    public string Title { get; set; } = "";
    public int Count { get; set; }
}

public class TopReaderDto
{
    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
    public int Count { get; set; }
}

public class TrendPointDto
{
    public string Date { get; set; } = "";
    public int Count { get; set; }
}