using Cortex.Mediator.Queries;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.GetMe
{
    public record GetMeQuery : IQuery<UserDto>;
}
