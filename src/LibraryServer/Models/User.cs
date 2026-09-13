namespace LibraryServer.Models;
public class User
{
    public int Id {get;set;}
    public string Username {get;set;} = string.Empty;
    public string PasswordHash {get;set;} = string.Empty;
    public string Salt {get;set;} = string.Empty;
    public string FullName {get;set;} = string.Empty;
    public UserRole Role {get;set;} = UserRole.Reader;
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
    public ICollection<Borrow> Borrows {get;set;} = new List<Borrow>();
    public ICollection<HoldQueue> Holds {get;set;} = new List<HoldQueue>();
    public ICollection<History> History {get;set;} = new List<History>();
}