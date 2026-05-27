using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Mpihub.Bff.Authorization;
using Mpihub.Bff.Data;
using Mpihub.Bff.MultiTenancy;

namespace Mpihub.Bff.Endpoints;

public static class MessageEndpoints
{
    public static IEndpointRouteBuilder MapMessageEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/channels/{channelId:guid}/messages",
            [Authorize(Policy = WorkspacePolicies.Member)]
            async (HttpContext ctx, AppDbContext db, Guid channelId) =>
            {
                var ws = ctx.GetWorkspace();

                var messages = await db.Messages
                    .AsNoTracking()
                    .Where(m => m.WorkspaceId == ws.WorkspaceId && m.ChannelId == channelId)
                    .OrderByDescending(m => m.CreatedAt)
                    .Take(50)
                    .Select(m => new { m.Id, m.Body, m.AuthorUserId, m.CreatedAt })
                    .ToListAsync();

                return Results.Ok(messages);
            });

        app.MapPost("/api/channels/{channelId:guid}/messages",
            [Authorize(Policy = WorkspacePolicies.Member)]
            async (HttpContext ctx, AppDbContext db, Guid channelId, CreateMessageRequest req) =>
            {
                var ws = ctx.GetWorkspace();
                var membership = ctx.GetMembership();

                var msg = new Mpihub.Bff.Data.Entities.Message
                {
                    Id = Guid.NewGuid(),
                    WorkspaceId = ws.WorkspaceId,
                    ChannelId = channelId,
                    AuthorUserId = membership.UserId,
                    Body = req.Body,
                    CreatedAt = DateTimeOffset.UtcNow
                };

                db.Messages.Add(msg);
                await db.SaveChangesAsync();

                return Results.Created($"{ctx.Request.PathBase}/api/channels/{channelId}/messages", new { msg.Id });
            });

        return app;
    }

    public sealed record CreateMessageRequest(string Body);
}
