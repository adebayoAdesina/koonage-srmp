using Srmp.Api.Enums;

namespace Srmp.Api.Features.RequestStatusHistories.Responses
{
    public record StatusHistoryDto(RequestStatus Status, string ChangedByName, DateTimeOffset ChangedAt, string? Note);
}
