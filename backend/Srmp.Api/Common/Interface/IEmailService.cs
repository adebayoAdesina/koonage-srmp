namespace Srmp.Api.Common.Interface
{
    public interface IEmailService
    {
        Task SendPasswordResetAsync(string email, string resetLink, CancellationToken cancellationToken);
    }
}
