using Cortex.Mediator.Commands;
using Srmp.Api.Enums;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.CreateServiceRequest
{
    // nullable, so a missing value is rejected instead of becoming the first enum member
    public record CreateServiceRequestCommand(
        string Title,
        string Description,
        RequestCategory? Category,
        RequestPriority? Priority) : ICommand<ServiceRequestDto>;
}
