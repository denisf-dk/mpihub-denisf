using Microsoft.EntityFrameworkCore;
using Mpihub.Bff.Auth;
using Mpihub.Bff.Data;

namespace Mpihub.Bff.MultiTenancy;

public sealed record WorkspaceMembership(Guid UserId, Guid WorkspaceId, string Role);

public static class WorkspaceMembershipHttpContextExtensions
{
    private static readonly object Key = new();

    public static void SetMembership(this HttpContext ctx, WorkspaceMembership m) => ctx.Items[Key] = m;

    public static WorkspaceMembership GetMembership(this HttpContext ctx)
        => ctx.Items.TryGetValue(Key, out var v) && v is WorkspaceMembership m
            ? m
            : throw new InvalidOperationException("WorkspaceMembership is not set.");
}

public sealed class WorkspaceMembershipMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        // Only for workspace routes (PathBase is rewritten by WorkspaceResolutionMiddleware)
        if (!context.Request.PathBase.Value?.StartsWith("/w/", StringComparison.OrdinalIgnoreCase) ?? true)
        {
            await next(context);
            return;
        }

        // If not authenticated, let authz handle it
        if (context.User?.Identity?.IsAuthenticated != true)
        {
            await next(context);
            return;
        }

        var ws = context.GetWorkspace();
        var sub = context.User.GetKeycloakSub();

        var db = context.RequestServices.GetRequiredService<AppDbContext>();

        // Ensure local user exists
        var user = await db.Users.SingleOrDefaultAsync(x => x.KeycloakSub == sub);
        if (user is null)
        {
            user = new Mpihub.Bff.Data.Entities.User
            {
                Id = Guid.NewGuid(),
                KeycloakSub = sub,
                Email = context.User.FindFirst("email")?.Value,
                Name = context.User.FindFirst("name")?.Value ?? context.User.Identity?.Name
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        var member = await db.WorkspaceMembers
            .AsNoTracking()
            .Where(m => m.WorkspaceId == ws.WorkspaceId && m.UserId == user.Id)
            .Select(m => new { m.UserId, m.WorkspaceId, m.Role })
            .SingleOrDefaultAsync();

        if (member is null)
        {
            // Hide workspace existence
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        context.SetMembership(new WorkspaceMembership(member.UserId, member.WorkspaceId, member.Role));

        await next(context);
    }
}
