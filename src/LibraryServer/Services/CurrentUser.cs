namespace LibraryServer.Services;
public static class CurrentUser
{
    public static int GetId(HttpContext ctx)
    {
        if (ctx.Request.Headers.TryGetValue("X-User-Id", out var raw)
            && int.TryParse(raw, out var id))
            return id;
        throw new InvalidOperationException(
            "JWT пока нет (принял НЕ Ислам)");
    }
}