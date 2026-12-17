using Carter;
using Cortex.Mediator;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.GetServiceRequests
{
    public class GetServiceRequestsEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("requests", async ([AsParameters] GetServiceRequestsRequest request, HttpContext httpContext, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var query = new GetServiceRequestsQuery(request, httpContext.Request.Path);
                var data = await mediator.SendQueryAsync<GetServiceRequestsQuery, PaginatedResponse<ServiceRequestDto>>(query, cancellationToken);

                var response = ApiResponse<PaginatedResponse<ServiceRequestDto>>.Ok(data, "Requests retrieved successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.ServiceRequests.GetDescription())
            .WithName(nameof(GetServiceRequestsEndpoint))
            .WithSummary("List all service requests (administrators)")
            .WithDescription("Every customer's requests. search matches ID, title or description. Newest first unless sort_order=Asc.")
            .Produces<ApiResponse<PaginatedResponse<ServiceRequestDto>>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .HasPermissions(AppPermissions.RequestViewAll);
        }
    }
}
