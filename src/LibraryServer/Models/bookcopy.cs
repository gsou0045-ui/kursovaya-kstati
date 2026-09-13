namespace LibraryServer.Models;
public class BookCopy
{
    public int Id {get;set;}
    public int BookId {get;set;}
    public Book Book {get;set;} = null!;
    public string InventoryNumber {get;set;} = string.Empty;
    public CopyStatus Status {get;set;} = CopyStatus.Available;
    public int? ReservedForUserId {get;set;}
    public User? ReservedForUser {get;set;}
    public DateTime? ReservedUntil {get;set;}
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
    public ICollection<Borrow> Borrows {get;set;} = new List<Borrow>();
}