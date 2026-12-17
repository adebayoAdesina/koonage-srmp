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
        private const int RecentActivityLimit = 4;

        public async Task<DashboardSummaryDto> Handle(GetSummaryQuery request, CancellationToken cancellationToken)
        {
            var ownerId = _currentUserService.RequestOwnerScope();
            var byStatus = await _repository.CountByStatusAsync(ownerId, cancellationToken);
            var byCategory = await _repository.CountByCategoryAsync(ownerId, cancellationToken);

            var total = byStatus.Values.Sum();
            var resolved = byStatus.GetValueOrDefault(RequestStatus.Resolved);

            return new DashboardSummaryDto(
                total,
                total - resolved,
                byStatus.GetValueOrDefault(RequestStatus.Submitted),
                byStatus.GetValueOrDefault(RequestStatus.Assigned),
                byStatus.GetValueOrDefault(RequestStatus.InProgress),
                resolved,
                await _repository.CountUnassignedAsync(ownerId, cancellationToken),
                // categories with no requests are listed as zero, so charts always get the same shape
                [.. Enum.GetValues<RequestCategory>().Select(category => new CategoryCountDto(category, byCategory.GetValueOrDefault(category)))],
                // who is working on what is for administrators only
                ownerId is null ? await _repository.GetWorkloadAsync(cancellationToken) : [],
                await _repository.GetRecentActivityAsync(ownerId, RecentActivityLimit, cancellationToken));
        }
    }
}
