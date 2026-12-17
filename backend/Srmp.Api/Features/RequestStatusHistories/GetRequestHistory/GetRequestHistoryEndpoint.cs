using Carter;
using Cortex.Mediator;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.RequestStatusHistories.Responses;

namespace Srmp.Api.Features.RequestStatusHistories.GetRequestHistory
{
    public class GetRequestHistoryEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("requests/{id}/history", async (string id, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendQueryAsync<GetRequestHistoryQuery, List<StatusHistoryDto>>(new GetRequestHistoryQuery(id), cancellationToken);

                var response = ApiResponse<List<StatusHistoryDto>>.Ok(data, "History retrieved successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.ServiceRequests.GetDescription())
            .WithName(nameof(GetRequestHistoryEndpoint))
            .WithSummary("Track a request's progress")
            .WithDescription("Every status the request has had, oldest first. Customers can only read their own.")
            .Produces<ApiResponse<List<StatusHistoryDto>>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .HasPermissions(AppPermissions.RequestViewOwn);
        }
    }
}
