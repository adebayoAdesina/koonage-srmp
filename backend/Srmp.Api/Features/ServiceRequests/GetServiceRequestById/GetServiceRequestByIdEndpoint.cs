using Carter;
using Cortex.Mediator;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.GetServiceRequestById
{
    public class GetServiceRequestByIdEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("requests/{id}", async (string id, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendQueryAsync<GetServiceRequestByIdQuery, ServiceRequestDto>(new GetServiceRequestByIdQuery(id), cancellationToken);

                var response = ApiResponse<ServiceRequestDto>.Ok(data, "Request retrieved successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.ServiceRequests.GetDescription())
            .WithName(nameof(GetServiceRequestByIdEndpoint))
            .WithSummary("Read one service request")
            .WithDescription("Customers can only read their own; anyone else's returns 404.")
            .Produces<ApiResponse<ServiceRequestDto>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .HasPermissions(AppPermissions.RequestViewOwn);
        }
    }
}
