using Cortex.Mediator.Commands;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Common.Interface;
using Srmp.Api.Features.ServiceRequests.Repository;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.AssignServiceRequest
{
    public class AssignServiceRequestCommandHandler(
        IServiceRequestRepository _repository,
        ICurrentUserService _currentUserService
    ) : ICommandHandler<AssignServiceRequestCommand, ServiceRequestDto>
    {
        public async Task<ServiceRequestDto> Handle(AssignServiceRequestCommand request, CancellationToken cancellationToken)
        {
            var serviceRequest = await _repository.FindForUpdateAsync(request.Id, cancellationToken);
            var assignee = await _repository.FindAdministratorAsync(request.AssigneeId, cancellationToken)
                ?? throw new BadRequestException("Requests can only be assigned to an administrator.");
            var actor = await _repository.FindUserAsync(_currentUserService.UserId!, cancellationToken);

            serviceRequest.Assign(assignee, actor);
            await _repository.SaveAsync(cancellationToken);

            return await _repository.GetAsync(request.Id, ownerId: null, cancellationToken);
        }
    }
}
