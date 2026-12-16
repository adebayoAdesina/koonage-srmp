namespace Srmp.Api.Configurations
{
    public class DatabaseSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
    }

    public class JwtSettings
    {
        public string Secret { get; set; } = string.Empty;
        public int ExpirationInDays { get; set; } = 7;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
    }

    public class RateLimitSettings
    {
        public RateLimitRule Global { get; set; } = new() { PermitLimit = 100, WindowInSeconds = 60 };
        public RateLimitRule Auth { get; set; } = new() { PermitLimit = 10, WindowInSeconds = 60 };
    }

    public class RateLimitRule
    {
        public int PermitLimit { get; set; }
        public int WindowInSeconds { get; set; }
    }

    public class SeedAdminSettings
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
