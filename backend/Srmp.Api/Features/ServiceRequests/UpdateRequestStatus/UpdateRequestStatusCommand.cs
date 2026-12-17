using Cortex.Mediator.Commands;
using Srmp.Api.Enums;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.UpdateRequestStatus
{
    public record UpdateRequestStatusBody(RequestStatus? Status, string? Note);

    public record UpdateRequestStatusCommand(string Id, RequestStatus? Status, string? Note) : ICommand<ServiceRequestDto>;
}
