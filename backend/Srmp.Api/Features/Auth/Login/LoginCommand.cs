using Cortex.Mediator.Commands;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.Login
{
    public record LoginCommand(string Email, string Password) : ICommand<LoginDto>;
}
