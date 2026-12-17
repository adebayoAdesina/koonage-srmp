using Srmp.Api.Entities;

namespace Srmp.Api.Features.Auth.Repository
{
    public interface IAuthRepository
    {
        Task<User?> FindByEmailAsync(string email);
        Task<User?> FindByIdAsync(string id);
        Task CreateCustomerAsync(User user, string password, CancellationToken cancellationToken);
        Task<bool> IsLockedOutAsync(User user);
        Task<bool> CheckPasswordAsync(User user, string password);
        Task RecordFailedSignInAsync(User user);
        Task ClearFailedSignInsAsync(User user);
        Task<bool> TryUpdateAsync(User user);
        Task<string> GetRoleAsync(User user);
        Task<string> CreatePasswordResetTokenAsync(User user);
        Task<bool> TryResetPasswordAsync(User user, string token, string newPassword);
    }
}
