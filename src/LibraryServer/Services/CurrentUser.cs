using System.Security.Claims;

namespace LibraryServer.Services;

public static class CurrentUser
{
    public static int GetId(HttpContext ctx)
    {

        var userIdStr = ctx.User.FindFirstValue("userId");
        
        if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var id))
        {
            throw new UnauthorizedAccessException("Пользователь не авторизован или токен невалиден");
        }
            
        return id;
    }
}