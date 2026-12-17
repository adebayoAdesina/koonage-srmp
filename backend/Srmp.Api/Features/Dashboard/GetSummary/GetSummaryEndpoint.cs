using Carter;
using Cortex.Mediator;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Dashboard.Responses;

namespace Srmp.Api.Features.Dashboard.GetSummary
{
    public class GetSummaryEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("dashboard/summary", async (IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendQueryAsync<GetSummaryQuery, DashboardSummaryDto>(new GetSummaryQuery(), cancellationToken);

                var response = ApiResponse<DashboardSummaryDto>.Ok(data, "Summary retrieved successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Dashboard.GetDescription())
            .WithName(nameof(GetSummaryEndpoint))
            .WithSummary("Dashboard totals")
            .WithDescription("Counts by status and category, unassigned count, latest status changes and, for administrators, workload per assignee. Customers see their own requests only.")
            .Produces<ApiResponse<DashboardSummaryDto>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .HasPermissions(AppPermissions.RequestViewOwn);
        }
    }
}
