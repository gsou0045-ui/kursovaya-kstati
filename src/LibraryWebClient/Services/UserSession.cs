namespace LibraryWebClient.Services;
public class UserSession
{
    public int UserId {get;private set;}
    public string Username {get; private set;} = "";
    public string Role {get; private set;} = "";
    public bool IsLoggedIn => UserId > 0;
    public void Login(int userId, string username, string role)
    {
        UserId = userId;
        Username = username;
        Role = role;
    }
    public void Logout()
    {
        UserId = 0;
        Username = "";
        Role = "";
    }
}