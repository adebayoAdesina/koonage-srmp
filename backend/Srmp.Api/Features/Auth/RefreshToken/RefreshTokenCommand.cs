using Cortex.Mediator.Commands;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.RefreshToken
{
    public record RefreshTokenCommand(string AccessToken, string RefreshToken) : ICommand<RefreshTokenDto>;
}
