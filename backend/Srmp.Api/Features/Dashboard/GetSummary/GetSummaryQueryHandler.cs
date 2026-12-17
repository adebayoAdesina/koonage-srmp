using Cortex.Mediator.Queries;
using Srmp.Api.Common.Interface;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Dashboard.Repository;
using Srmp.Api.Features.Dashboard.Responses;

namespace Srmp.Api.Features.Dashboard.GetSummary
{
    public class GetSummaryQueryHandler(
        IDashboardRepository _repository,
        ICurrentUserService _currentUserService
    ) : IQueryHandler<GetSummaryQuery, DashboardSummaryDto>
    {
        public async Task<DashboardSummaryDto> Handle(GetSummaryQuery request, CancellationToken cancellationToken)
        {
            var counts = await _repository.CountByStatusAsync(_currentUserService.RequestOwnerScope(), cancellationToken);

            // statuses with no requests are listed as zero, so charts always get the same shape
            var byStatus = Enum.GetValues<RequestStatus>()
                .ToDictionary(status => status.ToString(), status => counts.GetValueOrDefault(status));
            var total = counts.Values.Sum();
            var resolved = counts.GetValueOrDefault(RequestStatus.Resolved);

            return new DashboardSummaryDto(total, total - resolved, resolved, byStatus);
        }
    }
}
