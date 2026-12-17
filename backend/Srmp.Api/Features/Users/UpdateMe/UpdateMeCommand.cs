using Cortex.Mediator.Commands;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.UpdateMe
{
    public record UpdateMeCommand(string FullName) : ICommand<UserDto>;
}
