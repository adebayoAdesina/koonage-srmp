using Cortex.Mediator.Commands;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Srmp.Api.Common.Interface;
using Srmp.Api.Configurations;
using Srmp.Api.Entities;
using Srmp.Api.Features.Auth.Repository;

namespace Srmp.Api.Features.Auth.ForgotPassword
{
    public class ForgotPasswordCommandHandler(
        IAuthRepository _repository,
        IEmailService _emailService,
        IOptions<ClientSettings> _clientSettings
    ) : ICommandHandler<ForgotPasswordCommand>
    {
        public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.FindByEmailAsync(request.Email);
            if (user is null)
            {
                // the caller gets the same answer either way
                return;
            }

            var token = await _repository.CreatePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var link = QueryHelpers.AddQueryString(
                $"{_clientSettings.Value.BaseUrl.TrimEnd('/')}/reset-password",
                new Dictionary<string, string?> { ["email"] = user.Email, ["token"] = encodedToken });

            await _emailService.SendPasswordResetAsync(user.Email!, link, cancellationToken);
        }
    }
}
