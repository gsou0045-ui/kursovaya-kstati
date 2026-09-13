namespace LibraryServer.Models;
public class Borrow
{
    public int Id {get;set;}
    public int CopyId {get;set;}
    public BookCopy Copy {get;set;} = null!;
    public int UserId {get;set;}
    public User User {get;set;} = null!;
    public DateTime BorrowedAt {get;set;} = DateTime.UtcNow;
    public DateTime DueDate {get;set;}
    public DateTime? ReturnedAt {get;set;}
}