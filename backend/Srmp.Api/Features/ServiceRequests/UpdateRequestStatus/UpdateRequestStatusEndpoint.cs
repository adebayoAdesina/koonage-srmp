using Carter;
using Cortex.Mediator;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.ServiceRequests.Responses;

namespace Srmp.Api.Features.ServiceRequests.UpdateRequestStatus
{
    public class UpdateRequestStatusEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPatch("requests/{id}/status", async (string id, UpdateRequestStatusBody body, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var command = new UpdateRequestStatusCommand(id, body.Status, body.Note);
                var data = await mediator.SendCommandAsync<UpdateRequestStatusCommand, ServiceRequestDto>(command, cancellationToken);

                var response = ApiResponse<ServiceRequestDto>.Ok(data, "Status updated successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.ServiceRequests.GetDescription())
            .WithName(nameof(UpdateRequestStatusEndpoint))
            .WithSummary("Change a request's status (administrators)")
            .WithDescription("Allowed moves: Assigned to InProgress, InProgress to Resolved, and Resolved back to InProgress. The note is visible to the customer.")
            .Produces<ApiResponse<ServiceRequestDto>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .HasPermissions(AppPermissions.RequestUpdateStatus);
        }
    }
}
