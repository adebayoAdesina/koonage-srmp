using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Srmp.Api.Authorization.Requirements;

namespace Srmp.Api.Authorization.Providers
{
    public class CustomAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
        : DefaultAuthorizationPolicyProvider(options)
    {
        private const string RolePrefix = "HasRole:";
        private const string PermissionPrefix = "HasPermission:";

        public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            if (policyName.StartsWith(RolePrefix, StringComparison.OrdinalIgnoreCase))
            {
                var roles = policyName[RolePrefix.Length..].Split(',', StringSplitOptions.RemoveEmptyEntries);
                return new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddRequirements(new RoleRequirement(roles))
                    .Build();
            }

            if (policyName.StartsWith(PermissionPrefix, StringComparison.OrdinalIgnoreCase))
            {
                var permissions = policyName[PermissionPrefix.Length..].Split(',', StringSplitOptions.RemoveEmptyEntries);
                return new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddRequirements(new PermissionRequirement(permissions))
                    .Build();
            }

            return await base.GetPolicyAsync(policyName);
        }
    }
}
