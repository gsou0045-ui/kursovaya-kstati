namespace LibraryServer.Models;
public class HoldQueue
{
    public int Id {get;set;}
    public int BookId {get;set;}
    public Book Book {get;set;} = null!;
    public int UserId {get;set;}
    public User User {get;set;} = null!;
    public int OrderNumber {get;set;}
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
}