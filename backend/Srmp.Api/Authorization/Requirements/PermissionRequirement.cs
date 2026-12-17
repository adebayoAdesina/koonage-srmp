using Microsoft.AspNetCore.Authorization;

namespace Srmp.Api.Authorization.Requirements
{
    public class PermissionRequirement(params string[] permissions) : IAuthorizationRequirement
    {
        public string[] Permissions { get; } = permissions;
    }
}
