using Carter;
using Cortex.Mediator;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetTeam
{
    public class GetTeamEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("users/team", async (IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendQueryAsync<GetTeamQuery, List<TeamMemberDto>>(new GetTeamQuery(), cancellationToken);

                var response = ApiResponse<List<TeamMemberDto>>.Ok(data, "Team retrieved successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Users.GetDescription())
            .WithName(nameof(GetTeamEndpoint))
            .WithSummary("The support team (administrators)")
            .WithDescription("Every administrator with the number of open and resolved requests assigned to them, busiest first.")
            .Produces<ApiResponse<List<TeamMemberDto>>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .HasPermissions(AppPermissions.UserView);
        }
    }
}
