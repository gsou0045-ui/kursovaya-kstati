namespace LibraryServer.Models;
public class Book
{
    public int Id {get;set;}
    public string Title {get;set;} = string.Empty;
    public string Author {get;set;} = string.Empty;
    public string? ISBN {get;set;}
    public int? Year {get;set;}
    public string? Description {get;set;}
    public string? CoverImageUrl {get;set;}
    public string? InternationalTitle {get;set;}
    public string? ExternalLink {get;set;}
    public double AverageRating {get;set;} = 0;
    public int BorrowCount {get;set;} = 0;
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
    public ICollection<BookCopy> Copies {get;set;} = new List<BookCopy>();
    public ICollection<HoldQueue> Holds {get;set;} = new List<HoldQueue>();
    public int RatingCount {get;set;} = 0;
    public bool IsDeleted {get; set;} = false;
}