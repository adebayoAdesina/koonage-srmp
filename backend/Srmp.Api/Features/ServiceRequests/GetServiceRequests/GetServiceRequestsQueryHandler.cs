using Cortex.Mediator.Queries;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Extensions;
using Srmp.Api.Features.ServiceRequests.Repository;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.GetServiceRequests
{
    public class GetServiceRequestsQueryHandler(
        IServiceRequestRepository _repository
    ) : IQueryHandler<GetServiceRequestsQuery, PaginatedResponse<ServiceRequestDto>>
    {
        public async Task<PaginatedResponse<ServiceRequestDto>> Handle(GetServiceRequestsQuery request, CancellationToken cancellationToken)
        {
            // every customer's requests: the endpoint only lets administrators in
            var filter = request.Filters.ToFilter(ownerId: null);
            var page = await _repository.GetPageAsync(filter, request.Filters.Page ?? 1, request.Filters.PageSize ?? 15, cancellationToken);

            return page.ToPaginatedResponse(request.Path, filter.ToQueryString());
        }
    }
}
