using Cortex.Mediator.Queries;
using Srmp.Api.Common.Interface;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Extensions;
using Srmp.Api.Features.ServiceRequests.Repository;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.GetMyServiceRequests
{
    public class GetMyServiceRequestsQueryHandler(
        IServiceRequestRepository _repository,
        ICurrentUserService _currentUserService
    ) : IQueryHandler<GetMyServiceRequestsQuery, PaginatedResponse<ServiceRequestDto>>
    {
        public async Task<PaginatedResponse<ServiceRequestDto>> Handle(GetMyServiceRequestsQuery request, CancellationToken cancellationToken)
        {
            // the owner comes from the token, never from the request
            var filter = request.Filters.ToFilter(_currentUserService.UserId!);
            var page = await _repository.GetPageAsync(filter, request.Filters.Page ?? 1, request.Filters.PageSize ?? 15, cancellationToken);

            return page.ToPaginatedResponse(request.Path, filter.ToQueryString());
        }
    }
}
