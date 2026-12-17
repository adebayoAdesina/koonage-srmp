using Microsoft.AspNetCore.Identity;

namespace Srmp.Api.Entities
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        // only a hash is stored, so a leaked database cannot be used to sign in
        public string? RefreshTokenHash { get; set; }
        public DateTimeOffset? RefreshTokenExpiresAt { get; set; }
    }
}
