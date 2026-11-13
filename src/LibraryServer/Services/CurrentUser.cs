using System.Security.Claims;

namespace LibraryServer.Services;

public static class CurrentUser
{
    public static int GetId(HttpContext ctx)
    {
        var userIdStr = ctx.User.FindFirstValue("userId") ?? ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var id))
            throw new UnauthorizedAccessException("Не удалось получить ID пользователя из токена");
            
        return id;
    }
}