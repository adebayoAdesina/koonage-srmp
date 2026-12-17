using Srmp.Api.Enums;

namespace Srmp.Api.Features.Dashboard.Responses
{
    public record ActivityDto(
        string Id,
        string RequestId,
        string Title,
        RequestStatus Status,
        string ChangedByName,
        DateTimeOffset ChangedAt);
}
