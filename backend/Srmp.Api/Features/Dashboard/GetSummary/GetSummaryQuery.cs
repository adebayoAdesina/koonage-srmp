using Cortex.Mediator.Queries;
using Srmp.Api.Features.Dashboard.Responses;

namespace Srmp.Api.Features.Dashboard.GetSummary
{
    public record GetSummaryQuery : IQuery<DashboardSummaryDto>;
}
