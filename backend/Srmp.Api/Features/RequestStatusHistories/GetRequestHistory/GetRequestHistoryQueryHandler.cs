using Cortex.Mediator.Queries;
using Srmp.Api.Common.Interface;
using Srmp.Api.Extensions;
using Srmp.Api.Features.RequestStatusHistories.Repository;
using Srmp.Api.Features.RequestStatusHistories.Responses;

namespace Srmp.Api.Features.RequestStatusHistories.GetRequestHistory
{
    public class GetRequestHistoryQueryHandler(
        IRequestStatusHistoryRepository _repository,
        ICurrentUserService _currentUserService
    ) : IQueryHandler<GetRequestHistoryQuery, List<StatusHistoryDto>>
    {
        public async Task<List<StatusHistoryDto>> Handle(GetRequestHistoryQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetForRequestAsync(request.RequestId, _currentUserService.RequestOwnerScope(), cancellationToken);
        }
    }
}
