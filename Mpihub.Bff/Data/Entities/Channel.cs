namespace Mpihub.Bff.Data.Entities;

public sealed class Channel
{
    public Guid Id { get; set; }
    public Guid WorkspaceId { get; set; }
    public string Name { get; set; } = "";
    public bool IsPrivate { get; set; }
}
