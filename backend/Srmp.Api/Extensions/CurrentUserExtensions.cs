using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Interface;

namespace Srmp.Api.Extensions
{
    public static class CurrentUserExtensions
    {
        // the customer whose requests may be read, or null when the caller may read all of them
        public static string? RequestOwnerScope(this ICurrentUserService currentUser)
        {
            return currentUser.IsInRole(nameof(AppRole.Administrator)) ? null : currentUser.UserId;
        }
    }
}
