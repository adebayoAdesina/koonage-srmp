using Srmp.Api.Enums;

namespace Srmp.Api.Features.ServiceRequests.Repository
{
    // OwnerId limits the results to one customer, null means every request
    public record RequestFilter(
        string? OwnerId,
        string? Search,
        RequestStatus? Status,
        RequestCategory? Category,
        RequestPriority? Priority,
        string? AssignedToId,
        bool Open,
        bool Unassigned,
        SortOrder SortOrder);
}
