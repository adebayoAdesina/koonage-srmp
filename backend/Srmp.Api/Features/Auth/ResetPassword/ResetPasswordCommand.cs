using Cortex.Mediator.Commands;

namespace Srmp.Api.Features.Auth.ResetPassword
{
    public record ResetPasswordCommand(string Email, string Token, string Password, string ConfirmPassword) : ICommand;
}
