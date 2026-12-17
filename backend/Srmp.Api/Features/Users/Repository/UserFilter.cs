using Srmp.Api.Authorization.Enums;
using Srmp.Api.Enums;

namespace Srmp.Api.Features.Users.Repository
{
    public record UserFilter(string? Search, AppRole? Role, SortOrder SortOrder);
}
