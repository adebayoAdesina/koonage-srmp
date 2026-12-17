using Cortex.Mediator.Queries;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.GetServiceRequests
{
    public record GetServiceRequestsQuery(GetServiceRequestsRequest Filters, string Path)
        : IQuery<PaginatedResponse<ServiceRequestDto>>;
}
