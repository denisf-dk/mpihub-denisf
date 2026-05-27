using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Mpihub.Bff.Auth;
using Mpihub.Bff.Data;

namespace Mpihub.Bff.Endpoints;

public static class WorkspaceEndpoints
{
    public static IEndpointRouteBuilder MapWorkspaceEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/workspaces", [Authorize] async (HttpContext ctx, AppDbContext db) =>
        {
            var sub = ctx.User.GetKeycloakSub();
            var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.KeycloakSub == sub);
            if (user is null) return Results.Ok(Array.Empty<object>());

            var workspaces = await db.WorkspaceMembers
                .AsNoTracking()
                .Where(m => m.UserId == user.Id)
                .Join(db.Workspaces, m => m.WorkspaceId, w => w.Id,
                    (m, w) => new { w.Id, w.Slug, w.Name, role = m.Role })
                .OrderBy(x => x.Name)
                .ToListAsync();

            return Results.Ok(workspaces);
        });

        return app;
    }
}
