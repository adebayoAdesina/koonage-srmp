using Cortex.Mediator.Queries;
using Srmp.Api.Common.Interface;
using Srmp.Api.Extensions;
using Srmp.Api.Features.ServiceRequests.Repository;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.GetServiceRequestById
{
    public class GetServiceRequestByIdQueryHandler(
        IServiceRequestRepository _repository,
        ICurrentUserService _currentUserService
    ) : IQueryHandler<GetServiceRequestByIdQuery, ServiceRequestDto>
    {
        public async Task<ServiceRequestDto> Handle(GetServiceRequestByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAsync(request.Id, _currentUserService.RequestOwnerScope(), cancellationToken);
        }
    }
}
