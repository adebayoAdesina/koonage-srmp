using Cortex.Mediator.Commands;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.ForgotPassword
{
    public record ForgotPasswordCommand(string Email) : ICommand<ForgotPasswordDto>;
}
