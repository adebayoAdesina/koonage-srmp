using Carter;
using Cortex.Mediator;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.UpdateMe
{
    public class UpdateMeEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("users/me", async (UpdateMeCommand command, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var data = await mediator.SendCommandAsync<UpdateMeCommand, UserDto>(command, cancellationToken);

                var response = ApiResponse<UserDto>.Ok(data, "Account updated successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Users.GetDescription())
            .WithName(nameof(UpdateMeEndpoint))
            .WithSummary("Update your own name")
            .WithDescription("Email and role cannot be changed here.")
            .Produces<ApiResponse<UserDto>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
        }
    }
}
