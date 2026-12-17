using Carter;
using Cortex.Mediator;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Models.Paginated;
using Srmp.Api.Common.Models;
using Srmp.Api.Enums;
using Srmp.Api.Extensions;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetUsers
{
    public class GetUsersEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("users", async ([AsParameters] GetUsersRequest request, HttpContext httpContext, IMediator mediator, CancellationToken cancellationToken) =>
            {
                var query = new GetUsersQuery(
                    request.Page ?? 1,
                    request.PageSize ?? 15,
                    httpContext.Request.Path,
                    request.Search,
                    request.Role,
                    request.SortOrder ?? SortOrder.Asc);

                var data = await mediator.SendQueryAsync<GetUsersQuery, PaginatedResponse<UserDto>>(query, cancellationToken);

                var response = ApiResponse<PaginatedResponse<UserDto>>.Ok(data, "Users retrieved successfully");
                return Results.Json(response, statusCode: response.StatusCode);
            })
            .HasApiVersion(1)
            .WithTags(EndpointTag.Users.GetDescription())
            .WithName(nameof(GetUsersEndpoint))
            .WithSummary("List users (administrators)")
            .WithDescription("A page of accounts, 15 per page by default and 100 at most. search matches name or email, role filters to Customer or Administrator (use role=Administrator for assignees), sort_order sorts by name.")
            .Produces<ApiResponse<PaginatedResponse<UserDto>>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .HasPermissions(AppPermissions.UserView);
        }
    }
}
