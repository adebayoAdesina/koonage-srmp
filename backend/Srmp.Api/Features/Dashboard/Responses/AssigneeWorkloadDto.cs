namespace Srmp.Api.Features.Dashboard.Responses
{
    public record AssigneeWorkloadDto(string AssigneeId, string Name, int Open, int Resolved);
}
