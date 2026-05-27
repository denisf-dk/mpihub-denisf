using System.Security.Claims;

namespace Mpihub.Bff.Auth;

public sealed record CurrentUser(Guid UserId, string KeycloakSub);

public static class CurrentUserExtensions
{
    public static string GetKeycloakSub(this ClaimsPrincipal user)
        => user.FindFirstValue("sub")
           ?? throw new InvalidOperationException("Missing 'sub' claim (Keycloak subject).");
}
