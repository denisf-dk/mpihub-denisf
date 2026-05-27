namespace Mpihub.Bff.Data.Entities;

public sealed class Workspace
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
}
