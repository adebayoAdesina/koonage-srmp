using Cortex.Mediator.Commands;
using Srmp.Api.Common.Interface;
using Srmp.Api.Features.ServiceRequests.Repository;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.UpdateRequestStatus
{
    public class UpdateRequestStatusCommandHandler(
        IServiceRequestRepository _repository,
        ICurrentUserService _currentUserService
    ) : ICommandHandler<UpdateRequestStatusCommand, ServiceRequestDto>
    {
        public async Task<ServiceRequestDto> Handle(UpdateRequestStatusCommand request, CancellationToken cancellationToken)
        {
            var serviceRequest = await _repository.FindForUpdateAsync(request.Id, cancellationToken);
            var actor = await _repository.FindUserAsync(_currentUserService.UserId!, cancellationToken);

            serviceRequest.ChangeStatus(request.Status!.Value, actor, request.Note);
            await _repository.SaveAsync(cancellationToken);

            return await _repository.GetAsync(request.Id, ownerId: null, cancellationToken);
        }
    }
}
