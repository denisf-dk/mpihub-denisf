using Microsoft.EntityFrameworkCore;
using Mpihub.Bff.Data;

namespace Mpihub.Bff.MultiTenancy;

public sealed class WorkspaceResolutionMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var path = context.Request.Path.Value ?? "";
        if (!path.StartsWith("/w/", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        // ["w", "{slug}", ...]
        if (segments.Length < 2 || !segments[0].Equals("w", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsync("Invalid workspace route.");
            return;
        }

        var slug = segments[1];

        var db = context.RequestServices.GetRequiredService<AppDbContext>();
        var ws = await db.Workspaces
            .AsNoTracking()
            .Where(x => x.Slug == slug)
            .Select(x => new { x.Id, x.Slug })
            .SingleOrDefaultAsync();

        if (ws is null)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        context.SetWorkspace(new WorkspaceContext(ws.Id, ws.Slug));

        context.Request.PathBase = context.Request.PathBase.Add($"/w/{slug}");
        context.Request.Path = new PathString("/" + string.Join('/', segments.Skip(2)));

        await next(context);
    }
}
