using Srmp.Api.Authorization.Enums;

namespace Srmp.Api.Extensions
{
    public static class AuthorizationExtensions
    {
        extension(RouteHandlerBuilder builder)
        {
            public RouteHandlerBuilder HasRole(params string[] roles)
            {
                ArgumentNullException.ThrowIfNull(roles);
                if (roles.Length == 0)
                    throw new ArgumentException("At least one role must be specified.", nameof(roles));

                return builder.RequireAuthorization($"HasRole:{string.Join(",", roles)}");
            }

            public RouteHandlerBuilder HasRole(params AppRole[] roles)
                => builder.HasRole(roles.Select(r => r.ToString()).ToArray());

            public RouteHandlerBuilder HasPermissions(params string[] permissions)
            {
                ArgumentNullException.ThrowIfNull(permissions);
                if (permissions.Length == 0)
                    throw new ArgumentException("At least one permission must be specified.", nameof(permissions));

                return builder.RequireAuthorization($"HasPermission:{string.Join(",", permissions)}");
            }

            public RouteHandlerBuilder HasPermissions(params AppPermissions[] permissions)
                => builder.HasPermissions(permissions.Select(p => p.GetDescription()).ToArray());

            public RouteHandlerBuilder HasPermissions(AppPermissions permission)
                => builder.HasPermissions([permission.GetDescription()]);
        }
    }
}
