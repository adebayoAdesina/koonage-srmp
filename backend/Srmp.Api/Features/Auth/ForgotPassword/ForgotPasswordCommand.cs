using Cortex.Mediator.Commands;

namespace Srmp.Api.Features.Auth.ForgotPassword
{
    public record ForgotPasswordCommand(string Email) : ICommand;
}
