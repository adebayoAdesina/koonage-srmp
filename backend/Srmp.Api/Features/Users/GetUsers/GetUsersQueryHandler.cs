using Cortex.Mediator.Queries;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Users.Repository;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetUsers
{
    public class GetUsersQueryHandler(
        IUserRepository _userRepository
    ) : IQueryHandler<GetUsersQuery, PaginatedResponse<UserDto>>
    {
        public async Task<PaginatedResponse<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var filter = new UserFilter(request.Search, request.Role, request.SortOrder);
            var users = await _userRepository.GetAllAsync(filter, request.Page, request.PageSize, cancellationToken);

            return users.ToPaginatedResponse(request.Path, BuildExtraQuery(request));
        }

        // carried into the next and previous links, so changing page keeps the search and filters
        private static List<KeyValuePair<string, string?>> BuildExtraQuery(GetUsersQuery request)
        {
            var extra = new List<KeyValuePair<string, string?>> { new("sort_order", request.SortOrder.ToString()) };

            if (!string.IsNullOrWhiteSpace(request.Search))
                extra.Add(new("search", request.Search));

            if (request.Role is not null)
                extra.Add(new("role", request.Role.ToString()));

            return extra;
        }
    }
}
