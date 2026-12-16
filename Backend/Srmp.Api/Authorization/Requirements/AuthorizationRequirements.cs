using Microsoft.AspNetCore.Authorization;

namespace Srmp.Api.Authorization.Requirements
{
    public class PermissionRequirement(params string[] permissions) : IAuthorizationRequirement
    {
        public string[] Permissions { get; } = permissions;
    }

    public class RoleRequirement(params string[] roles) : IAuthorizationRequirement
    {
        public string[] Roles { get; } = roles;
    }
}
