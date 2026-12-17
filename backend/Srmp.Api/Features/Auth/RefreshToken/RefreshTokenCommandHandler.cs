using Cortex.Mediator.Commands;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Common.Interface;
using Srmp.Api.Entities;
using Srmp.Api.Features.Auth.Repository;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.RefreshToken
{
    public class RefreshTokenCommandHandler(
        IAuthRepository _repository,
        ITokenService _tokenService
    ) : ICommandHandler<RefreshTokenCommand, RefreshTokenDto>
    {
        private const string InvalidTokens = "Invalid access token or refresh token.";

        public async Task<RefreshTokenDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            // the access token has probably expired, it is only read to find out who is asking
            var userId = ReadUserId(request.AccessToken);
            var user = userId is null ? null : await _repository.FindByIdAsync(userId);

            if (user is null || !_tokenService.IsRefreshTokenValid(user, request.RefreshToken))
            {
                throw new UnauthorizedException(InvalidTokens);
            }

            // every refresh hands out a new token, the one just used stops working
            var refreshToken = _tokenService.IssueRefreshToken(user);
            if (!await _repository.TryUpdateAsync(user))
            {
                // two refreshes raced with the same token, only one may win
                throw new UnauthorizedException(InvalidTokens);
            }

            return new RefreshTokenDto
            {
                AccessToken = await _tokenService.GenerateAccessToken(user),
                RefreshToken = refreshToken,
                Expiration = user.RefreshTokenExpiresAt!.Value
            };
        }

        private string? ReadUserId(string accessToken)
        {
            try
            {
                return _tokenService.GetPrincipalFromExpiredToken(accessToken).FindFirstValue(ClaimTypes.NameIdentifier);
            }
            catch (Exception ex) when (ex is SecurityTokenException or ArgumentException)
            {
                throw new UnauthorizedException(InvalidTokens);
            }
        }
    }
}
