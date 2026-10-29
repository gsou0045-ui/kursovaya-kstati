namespace LibraryServer.Models;
public class Book
{
    public int Id {get; set;}
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? ISBN { get; set; }
    public int? Year { get; set; }
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; } // Ссылка на картинку (обложку)
    public string? InternationalTitle { get; set; } // Международное название
    public string? ExternalLink { get; set; } // Ссылка на вики/страницу
    public double AverageRating { get; set; } = 0; // Оценка читателей
    public int BorrowCount { get; set; } = 0; // Сколько раз брали

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
    public ICollection<HoldQueue> Holds { get; set; } = new List<HoldQueue>();
}