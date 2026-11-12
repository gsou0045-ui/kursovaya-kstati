namespace LibraryServer.Models;
public class History
{
    public int Id {get;set;}
    public int UserId {get;set;}
    public User User {get;set;} = null!;
    public ActionType ActionType {get;set;}
    public DateTime Timestamp {get;set;} = DateTime.UtcNow;
    public string? Details {get;set;}
    public int? EntityId {get; set;}
}