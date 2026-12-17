using Cortex.Mediator.Queries;
using Srmp.Api.Common.Interface;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.ServiceRequests.Repository;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.GetServiceRequests
{
    public class GetServiceRequestsQueryHandler(
        IServiceRequestRepository _repository,
        ICurrentUserService _currentUserService
    ) : IQueryHandler<GetServiceRequestsQuery, PaginatedResponse<ServiceRequestDto>>
    {
        public async Task<PaginatedResponse<ServiceRequestDto>> Handle(GetServiceRequestsQuery request, CancellationToken cancellationToken)
        {
            var filters = request.Filters;
            var filter = new RequestFilter(
                _currentUserService.RequestOwnerScope(),
                filters.Search,
                filters.Status,
                filters.Category,
                filters.Priority,
                filters.AssignedToId,
                filters.SortOrder ?? SortOrder.Desc);

            var page = await _repository.GetPageAsync(filter, filters.Page ?? 1, filters.PageSize ?? 15, cancellationToken);

            return page.ToPaginatedResponse(request.Path, BuildExtraQuery(filter));
        }

        // carried into the next and previous links, so changing page keeps the search and filters
        private static List<KeyValuePair<string, string?>> BuildExtraQuery(RequestFilter filter)
        {
            var extra = new List<KeyValuePair<string, string?>>
            {
                new("sort_order", filter.SortOrder.ToString()),
                new("search", filter.Search),
                new("status", filter.Status?.ToString()),
                new("category", filter.Category?.ToString()),
                new("priority", filter.Priority?.ToString()),
                new("assigned_to", filter.AssignedToId)
            };

            return extra.Where(pair => !string.IsNullOrWhiteSpace(pair.Value)).ToList();
        }
    }
}
