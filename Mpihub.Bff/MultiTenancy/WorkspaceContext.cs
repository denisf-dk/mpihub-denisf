namespace Mpihub.Bff.MultiTenancy;

public sealed record WorkspaceContext(Guid WorkspaceId, string Slug);

public static class WorkspaceHttpContextExtensions
{
    private static readonly object Key = new();

    public static void SetWorkspace(this HttpContext ctx, WorkspaceContext ws) => ctx.Items[Key] = ws;

    public static WorkspaceContext GetWorkspace(this HttpContext ctx)
        => ctx.Items.TryGetValue(Key, out var v) && v is WorkspaceContext ws
            ? ws
            : throw new InvalidOperationException("WorkspaceContext is not set.");
}
