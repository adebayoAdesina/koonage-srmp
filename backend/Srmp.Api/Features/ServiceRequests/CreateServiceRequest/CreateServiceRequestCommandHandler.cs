using Cortex.Mediator.Commands;
using Srmp.Api.Common.Interface;
using Srmp.Api.Entities;
using Srmp.Api.Features.ServiceRequests.Repository;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.CreateServiceRequest
{
    public class CreateServiceRequestCommandHandler(
        IServiceRequestRepository _repository,
        ICurrentUserService _currentUserService
    ) : ICommandHandler<CreateServiceRequestCommand, ServiceRequestDto>
    {
        public async Task<ServiceRequestDto> Handle(CreateServiceRequestCommand request, CancellationToken cancellationToken)
        {
            var customer = await _repository.FindUserAsync(_currentUserService.UserId!, cancellationToken);
            var serviceRequest = ServiceRequest.Submit(
                request.Title, request.Description, request.Category!.Value, request.Priority!.Value, customer);

            _repository.Add(serviceRequest);
            await _repository.SaveAsync(cancellationToken);

            return await _repository.GetAsync(serviceRequest.Id, customer.Id, cancellationToken);
        }
    }
}
