namespace Srmp.Api.Features.Dashboard.Responses
{
    // Pending means any status other than Resolved
    public record DashboardSummaryDto(int Total, int Pending, int Resolved, Dictionary<string, int> ByStatus);
}
