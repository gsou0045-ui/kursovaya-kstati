namespace LibraryWebClient.Services;

public class UserSession
{
    public int UserId { get; private set; }
    public string Username { get; private set; } = "";
    public string Role { get; private set; } = "";
    public string Token { get; private set; } = "";
    public bool IsLoggedIn => UserId > 0;
    
    public event Action? OnChange;

    public void Login(int userId, string username, string role, string token)
    {
        UserId = userId;
        Username = username;
        Role = role;
        Token = token;
        OnChange?.Invoke(); 
    }

    public void Logout()
    {
        UserId = 0;
        Username = "";
        Role = "";
        Token = "";
        OnChange?.Invoke(); 
    }
}