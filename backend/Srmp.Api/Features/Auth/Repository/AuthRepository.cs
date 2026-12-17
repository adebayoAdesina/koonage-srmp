using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Srmp.Api.Attributes;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Common.Exceptions;
using Srmp.Api.Data;
using Srmp.Api.Entities;
using Srmp.Api.Extensions;

namespace Srmp.Api.Features.Auth.Repository
{
    // accounts are stored through ASP.NET Identity, which handles password hashing and lockout
    [ScopedService]
    public class AuthRepository(UserManager<User> userManager, AppDbContext dbContext) : IAuthRepository
    {
        private const string EmailTaken = "A user with this email already exists.";

        public Task<User?> FindByEmailAsync(string email) => userManager.FindByEmailAsync(email);

        public Task<User?> FindByIdAsync(string id) => userManager.FindByIdAsync(id);

        public async Task CreateCustomerAsync(User user, string password, CancellationToken cancellationToken)
        {
            if (await userManager.FindByEmailAsync(user.Email!) is not null)
            {
                throw new ConflictException(EmailTaken);
            }

            // the account and its role are saved together, so there's never an account without a role
            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                ThrowIfFailed(await userManager.CreateAsync(user, password));
                ThrowIfFailed(await userManager.AddToRoleAsync(user, nameof(AppRole.Customer)));
                await transaction.CommitAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (ex.IsUniqueViolation())
            {
                throw new ConflictException(EmailTaken);
            }
        }

        public Task<bool> IsLockedOutAsync(User user) => userManager.IsLockedOutAsync(user);

        public Task<bool> CheckPasswordAsync(User user, string password) => userManager.CheckPasswordAsync(user, password);

        public Task RecordFailedSignInAsync(User user) => userManager.AccessFailedAsync(user);

        public Task ClearFailedSignInsAsync(User user) => userManager.ResetAccessFailedCountAsync(user);

        public async Task<bool> TryUpdateAsync(User user) => (await userManager.UpdateAsync(user)).Succeeded;

        public async Task<string> GetRoleAsync(User user) => (await userManager.GetRolesAsync(user)).Single();

        public Task<string> CreatePasswordResetTokenAsync(User user) => userManager.GeneratePasswordResetTokenAsync(user);

        public async Task<bool> TryResetPasswordAsync(User user, string token, string newPassword)
        {
            return (await userManager.ResetPasswordAsync(user, token, newPassword)).Succeeded;
        }

        private static void ThrowIfFailed(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new BadRequestException(string.Join(" ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
