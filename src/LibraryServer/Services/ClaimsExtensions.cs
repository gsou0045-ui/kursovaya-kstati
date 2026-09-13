using System.Security.Claims;
namespace LibraryServer.Services;
public static class ClaimsExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue("userId")
               ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(raw))
            throw new UnauthorizedAccessException("UserId not found in token");
        return int.Parse(raw);
    }
}