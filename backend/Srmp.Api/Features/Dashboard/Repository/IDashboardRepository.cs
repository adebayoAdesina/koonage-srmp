using Srmp.Api.Enums;

namespace Srmp.Api.Features.Dashboard.Repository
{
    public interface IDashboardRepository
    {
        Task<Dictionary<RequestStatus, int>> CountByStatusAsync(string? ownerId, CancellationToken cancellationToken);
    }
}
