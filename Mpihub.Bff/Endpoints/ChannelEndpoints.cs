using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Mpihub.Bff.Authorization;
using Mpihub.Bff.Data;
using Mpihub.Bff.MultiTenancy;

namespace Mpihub.Bff.Endpoints;

public static class ChannelEndpoints
{
    public static IEndpointRouteBuilder MapChannelEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/channels", [Authorize(Policy = WorkspacePolicies.Member)] async (HttpContext ctx, AppDbContext db) =>
        {
            var ws = ctx.GetWorkspace();

            var channels = await db.Channels
                .AsNoTracking()
                .Where(c => c.WorkspaceId == ws.WorkspaceId)
                .OrderBy(c => c.Name)
                .Select(c => new { c.Id, c.Name, c.IsPrivate })
                .ToListAsync();

            return Results.Ok(channels);
        });

        app.MapPost("/api/channels", [Authorize(Policy = WorkspacePolicies.Admin)] async (HttpContext ctx, AppDbContext db, CreateChannelRequest req) =>
        {
            var ws = ctx.GetWorkspace();

            var channel = new Mpihub.Bff.Data.Entities.Channel
            {
                Id = Guid.NewGuid(),
                WorkspaceId = ws.WorkspaceId,
                Name = req.Name.Trim(),
                IsPrivate = req.IsPrivate
            };

            db.Channels.Add(channel);
            await db.SaveChangesAsync();

            return Results.Created($"{ctx.Request.PathBase}/api/channels", new { channel.Id, channel.Name, channel.IsPrivate });
        });

        return app;
    }

    public sealed record CreateChannelRequest(string Name, bool IsPrivate);
}
