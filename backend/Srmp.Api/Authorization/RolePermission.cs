using Srmp.Api.Authorization.Enums;

namespace Srmp.Api.Authorization
{
    public static class RolePermission
    {
        public static readonly AppPermissions[] Customer =
        [
            AppPermissions.RequestCreate,
            AppPermissions.RequestViewOwn
        ];

        public static readonly AppPermissions[] Administrator = [.. Enum.GetValues<AppPermissions>()];

        public static AppPermissions[] GetPermissions(AppRole role)
        {
            return role switch
            {
                AppRole.Administrator => Administrator,
                AppRole.Customer => Customer,
                _ => []
            };
        }

        public static AppPermissions[] GetPermissions(string role)
        {
            return Enum.TryParse<AppRole>(role, ignoreCase: true, out var appRole)
                ? GetPermissions(appRole)
                : [];
        }
    }
}
