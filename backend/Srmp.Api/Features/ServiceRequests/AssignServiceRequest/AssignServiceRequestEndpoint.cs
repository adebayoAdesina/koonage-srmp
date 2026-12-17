using Carter;
using Cortex.Mediator;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.AssignServiceRequest
{
    public class AssignServiceRequestEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPatch("requests/{id}/assign", async (string id, AssignServiceRequestBody body, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var command = new AssignServiceRequestCommand(id, body.AssigneeId);
                var data = await mediator.SendCommandAsync<AssignServiceRequestCommand, ServiceRequestDto>(command, cancellationToken);

                var response = ApiResponse<ServiceRequestDto>.Ok(data, "Request assigned successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.ServiceRequests.GetDescription())
            .WithName(nameof(AssignServiceRequestEndpoint))
            .WithSummary("Assign a request (administrators)")
            .WithDescription("The assignee must be an administrator. A Submitted request becomes Assigned.")
            .Produces<ApiResponse<ServiceRequestDto>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .HasPermissions(AppPermissions.RequestAssign);
        }
    }
}
