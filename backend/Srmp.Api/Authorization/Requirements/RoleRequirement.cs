using Microsoft.AspNetCore.Authorization;

namespace Srmp.Api.Authorization.Requirements
{
    public class RoleRequirement(params string[] roles) : IAuthorizationRequirement
    {
        public string[] Roles { get; } = roles;
    }
}
