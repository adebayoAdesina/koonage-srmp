using Cortex.Mediator.Commands;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.AssignServiceRequest
{
    public record AssignServiceRequestBody(string AssigneeId);

    public record AssignServiceRequestCommand(string Id, string AssigneeId) : ICommand<ServiceRequestDto>;
}
