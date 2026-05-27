namespace Mpihub.Bff.Data.Entities;

public sealed class User
{
    public Guid Id { get; set; }
    public string KeycloakSub { get; set; } = "";
    public string? Email { get; set; }
    public string? Name { get; set; }
}
