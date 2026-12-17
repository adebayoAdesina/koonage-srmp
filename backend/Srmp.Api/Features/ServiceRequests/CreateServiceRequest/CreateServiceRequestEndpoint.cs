using Carter;
using Cortex.Mediator;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.CreateServiceRequest
{
    public class CreateServiceRequestEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("requests", async (CreateServiceRequestCommand command, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendCommandAsync<CreateServiceRequestCommand, ServiceRequestDto>(command, cancellationToken);

                var response = ApiResponse<ServiceRequestDto>.Ok(data, "Request submitted successfully", StatusCodes.Status201Created);
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.ServiceRequests.GetDescription())
            .WithName(nameof(CreateServiceRequestEndpoint))
            .WithSummary("Submit a service request (customers)")
            .WithDescription("The request belongs to the signed-in customer and starts as Submitted.")
            .Produces<ApiResponse<ServiceRequestDto>>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            // a role, not a permission: administrators hold every permission but do not submit requests
            .HasRole(AppRole.Customer);
        }
    }
}
