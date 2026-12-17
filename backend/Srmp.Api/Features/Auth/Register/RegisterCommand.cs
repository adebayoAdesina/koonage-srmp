using Cortex.Mediator.Commands;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.Register
{
    public record RegisterCommand(string FullName, string Email, string Password, string ConfirmPassword) : ICommand<RegisterDto>;
}
