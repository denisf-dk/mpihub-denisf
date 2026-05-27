using Microsoft.AspNetCore.Authorization;
using Mpihub.Bff.MultiTenancy;

namespace Mpihub.Bff.Authorization;

public sealed class WorkspaceAuthorizationHandler : AuthorizationHandler<WorkspaceRoleRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, WorkspaceRoleRequirement requirement)
    {
        if (context.Resource is not HttpContext httpContext)
            return Task.CompletedTask;

        if (!httpContext.Items.Values.OfType<WorkspaceMembership>().Any())
            return Task.CompletedTask;

        var membership = httpContext.GetMembership();

        if (requirement.AllowedRoles.Any(r => string.Equals(r, membership.Role, StringComparison.OrdinalIgnoreCase)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
