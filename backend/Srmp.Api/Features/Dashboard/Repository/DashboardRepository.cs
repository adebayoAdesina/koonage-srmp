using Microsoft.EntityFrameworkCore;
using Srmp.Api.Attributes;
using Srmp.Api.Data;
using Srmp.Api.Enums;

namespace Srmp.Api.Features.Dashboard.Repository
{
    [ScopedService]
    public class DashboardRepository(AppDbContext dbContext) : IDashboardRepository
    {
        public async Task<Dictionary<RequestStatus, int>> CountByStatusAsync(string? ownerId, CancellationToken cancellationToken)
        {
            return await dbContext.ServiceRequests
                .Where(r => ownerId == null || r.CustomerId == ownerId)
                .GroupBy(r => r.Status)
                .Select(group => new { Status = group.Key, Count = group.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count, cancellationToken);
        }
    }
}
