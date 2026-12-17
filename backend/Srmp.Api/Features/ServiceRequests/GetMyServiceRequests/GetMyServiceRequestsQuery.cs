using Cortex.Mediator.Queries;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Features.ServiceRequests.GetServiceRequests;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.GetMyServiceRequests
{
    public record GetMyServiceRequestsQuery(GetServiceRequestsRequest Filters, string Path)
        : IQuery<PaginatedResponse<ServiceRequestDto>>;
}
