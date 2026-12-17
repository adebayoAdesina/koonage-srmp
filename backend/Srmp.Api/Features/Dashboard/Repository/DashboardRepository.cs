using Microsoft.EntityFrameworkCore;
using Srmp.Api.Attributes;
using Srmp.Api.Data;
using Srmp.Api.Entities;
using Srmp.Api.Enums;
using Srmp.Api.Features.Dashboard.Responses;

namespace Srmp.Api.Features.Dashboard.Repository
{
    [ScopedService]
    public class DashboardRepository(AppDbContext dbContext) : IDashboardRepository
    {
        public async Task<Dictionary<RequestStatus, int>> CountByStatusAsync(string? ownerId, CancellationToken cancellationToken)
        {
            return await VisibleTo(ownerId)
                .GroupBy(r => r.Status)
                .Select(group => new { group.Key, Count = group.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);
        }

        public async Task<Dictionary<RequestCategory, int>> CountByCategoryAsync(string? ownerId, CancellationToken cancellationToken)
        {
            return await VisibleTo(ownerId)
                .GroupBy(r => r.Category)
                .Select(group => new { group.Key, Count = group.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);
        }

        public async Task<int> CountUnassignedAsync(string? ownerId, CancellationToken cancellationToken)
        {
            return await VisibleTo(ownerId)
                .CountAsync(r => r.AssignedToId == null && r.Status != RequestStatus.Resolved, cancellationToken);
        }

        public async Task<List<AssigneeWorkloadDto>> GetWorkloadAsync(CancellationToken cancellationToken)
        {
            var rows = await dbContext.ServiceRequests
                .Where(r => r.AssignedToId != null)
                .GroupBy(r => new { r.AssignedToId, r.AssignedTo!.FirstName, r.AssignedTo.LastName })
                .Select(group => new
                {
                    group.Key,
                    Open = group.Count(r => r.Status != RequestStatus.Resolved),
                    Resolved = group.Count(r => r.Status == RequestStatus.Resolved)
                })
                .ToListAsync(cancellationToken);

            return rows
                .Select(row => new AssigneeWorkloadDto(
                    row.Key.AssignedToId!, $"{row.Key.FirstName} {row.Key.LastName}".Trim(), row.Open, row.Resolved))
                .OrderByDescending(row => row.Open)
                .ThenBy(row => row.Name)
                .ToList();
        }

        public async Task<List<ActivityDto>> GetRecentActivityAsync(string? ownerId, int limit, CancellationToken cancellationToken)
        {
            return await dbContext.RequestStatusHistories
                .Where(h => ownerId == null || h.ServiceRequest.CustomerId == ownerId)
                .OrderByDescending(h => h.ChangedAt)
                .ThenByDescending(h => h.Id)
                .Take(limit)
                .Select(h => new ActivityDto(h.Id, h.ServiceRequestId, h.ServiceRequest.Title, h.Status, h.ChangedByName, h.ChangedAt))
                .ToListAsync(cancellationToken);
        }

        private IQueryable<ServiceRequest> VisibleTo(string? ownerId)
        {
            return dbContext.ServiceRequests.Where(r => ownerId == null || r.CustomerId == ownerId);
        }
    }
}
