using Srmp.Api.Attributes;
using Srmp.Api.Common.Interface;

namespace Srmp.Api.Common.Services
{
    // No email provider is wired up yet. In Development the link is written to the log so the flow can be tried.
    [ScopedService]
    public class EmailService(IHostEnvironment environment, ILogger<EmailService> logger) : IEmailService
    {
        public Task SendPasswordResetAsync(string email, string resetLink, CancellationToken cancellationToken)
        {
            if (environment.IsDevelopment())
            {
                logger.LogInformation("Password reset link for {Email}: {ResetLink}", email, resetLink);
            }
            else
            {
                // a reset link in production logs would let anyone who reads them take over the account
                logger.LogWarning("A password reset was requested but no email provider is configured.");
            }

            return Task.CompletedTask;
        }
    }
}
