using Microsoft.EntityFrameworkCore;
using Srmp.Api.Attributes;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Data;
using Srmp.Api.Features.RequestStatusHistories.Responses;

namespace Srmp.Api.Features.RequestStatusHistories.Repository
{
    [ScopedService]
    public class RequestStatusHistoryRepository(AppDbContext dbContext) : IRequestStatusHistoryRepository
    {
        public async Task<List<StatusHistoryDto>> GetForRequestAsync(string requestId, string? ownerId, CancellationToken cancellationToken)
        {
            var history = await dbContext.RequestStatusHistories
                .AsNoTracking()
                .Where(h => h.ServiceRequestId == requestId && (ownerId == null || h.ServiceRequest.CustomerId == ownerId))
                .OrderBy(h => h.ChangedAt)
                .ThenBy(h => h.Id)
                .Select(h => new StatusHistoryDto(h.Status, h.ChangedByName, h.ChangedAt, h.Note))
                .ToListAsync(cancellationToken);

            // every request has at least its "Submitted" row, so nothing means not found or not yours
            return history.Count > 0 ? history : throw new NotFoundException("Service request not found.");
        }
    }
}
