namespace Srmp.Api.Features.Dashboard.Responses
{
    // Pending means any status other than Resolved. Unassigned counts pending requests with no assignee.
    public record DashboardSummaryDto(
        int Total,
        int Pending,
        int Submitted,
        int Assigned,
        int InProgress,
        int Resolved,
        int Unassigned,
        List<CategoryCountDto> ByCategory,
        List<AssigneeWorkloadDto> Workload,
        List<ActivityDto> RecentActivity);
}
