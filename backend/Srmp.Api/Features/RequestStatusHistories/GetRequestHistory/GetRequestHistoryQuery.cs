using Cortex.Mediator.Queries;
using Srmp.Api.Features.RequestStatusHistories.Responses;

namespace Srmp.Api.Features.RequestStatusHistories.GetRequestHistory
{
    public record GetRequestHistoryQuery(string RequestId) : IQuery<List<StatusHistoryDto>>;
}
