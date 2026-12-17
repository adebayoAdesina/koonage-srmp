using Srmp.Api.Enums;
using Srmp.Api.Features.Dashboard.Responses;

namespace Srmp.Api.Features.Dashboard.Repository
{
    // ownerId limits every answer to one customer's requests, null means all of them
    public interface IDashboardRepository
    {
        Task<Dictionary<RequestStatus, int>> CountByStatusAsync(string? ownerId, CancellationToken cancellationToken);
        Task<Dictionary<RequestCategory, int>> CountByCategoryAsync(string? ownerId, CancellationToken cancellationToken);
        Task<int> CountUnassignedAsync(string? ownerId, CancellationToken cancellationToken);
        Task<List<AssigneeWorkloadDto>> GetWorkloadAsync(CancellationToken cancellationToken);
        Task<List<ActivityDto>> GetRecentActivityAsync(string? ownerId, int limit, CancellationToken cancellationToken);
    }
}
