using Cortex.Mediator.Queries;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Enums;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetUsers
{
    public record GetUsersQuery(
        int Page,
        int PageSize,
        string Path,
        string? Search,
        AppRole? Role,
        SortOrder SortOrder) : IQuery<PaginatedResponse<UserDto>>;
}
