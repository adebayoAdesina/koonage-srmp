using Srmp.Api.Features.RequestStatusHistories.Responses;

namespace Srmp.Api.Features.RequestStatusHistories.Repository
{
    // read only: rows are written by ServiceRequest itself, in the same save as the status change
    public interface IRequestStatusHistoryRepository
    {
        Task<List<StatusHistoryDto>> GetForRequestAsync(string requestId, string? ownerId, CancellationToken cancellationToken);
    }
}
