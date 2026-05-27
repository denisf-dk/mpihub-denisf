using Microsoft.AspNetCore.Authorization;

namespace Mpihub.Bff.Authorization;

public sealed class WorkspaceRoleRequirement : IAuthorizationRequirement
{
    public WorkspaceRoleRequirement(params string[] allowedRoles)
        => AllowedRoles = allowedRoles;

    public IReadOnlyCollection<string> AllowedRoles { get; }
}
