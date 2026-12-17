using Cortex.Mediator.Commands;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Common.Interface;
using Srmp.Api.Configurations;
using Srmp.Api.Entities;
using Srmp.Api.Features.Auth.Repository;
using Srmp.Api.Features.Auth.Responses;

namespace Srmp.Api.Features.Auth.ForgotPassword
{
    public class ForgotPasswordCommandHandler(
        IAuthRepository _repository,
        IEmailService _emailService,
        IOptions<ClientSettings> _clientSettings
    ) : ICommandHandler<ForgotPasswordCommand, ForgotPasswordDto>
    {
        public async Task<ForgotPasswordDto> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.FindByEmailAsync(request.Email);
            var direct = _clientSettings.Value.AllowPasswordResetWithoutEmail;
            if (user is null)
            {
                // by email, the caller gets the same answer either way
                return direct ? throw new NotFoundException("No account uses that email address.") : new ForgotPasswordDto(null);
            }

            var token = await _repository.CreatePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            // anyone who knows the email can now set its password, so this is for local development only
            if (direct)
            {
                return new ForgotPasswordDto(encodedToken);
            }

            var link = QueryHelpers.AddQueryString(
                $"{_clientSettings.Value.BaseUrl.TrimEnd('/')}/reset-password",
                new Dictionary<string, string?> { ["email"] = user.Email, ["token"] = encodedToken });

            await _emailService.SendPasswordResetAsync(user.Email!, link, cancellationToken);
            return new ForgotPasswordDto(null);
        }
    }
}
