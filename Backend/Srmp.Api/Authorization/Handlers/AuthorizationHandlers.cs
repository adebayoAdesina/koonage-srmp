using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Srmp.Api.Authorization.Requirements;
using Srmp.Api.Extensions;

namespace Srmp.Api.Authorization.Handlers
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value);
            var grantedPermissions = roles
                .SelectMany(RolePermission.GetPermissions)
                .Select(p => p.GetDescription())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (requirement.Permissions.All(grantedPermissions.Contains))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }

    public class RoleAuthorizationHandler : AuthorizationHandler<RoleRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RoleRequirement requirement)
        {
            if (requirement.Roles.Any(role => context.User.IsInRole(role)))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
