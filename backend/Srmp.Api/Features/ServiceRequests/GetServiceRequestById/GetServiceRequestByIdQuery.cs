using Cortex.Mediator.Queries;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.GetServiceRequestById
{
    public record GetServiceRequestByIdQuery(string Id) : IQuery<ServiceRequestDto>;
}
