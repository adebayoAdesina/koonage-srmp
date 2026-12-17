namespace Srmp.Api.Configurations
{
    public class RateLimitSettings
    {
        public RateLimitRule Global { get; set; } = new() { PermitLimit = 100, WindowInSeconds = 60 };
        public RateLimitRule Auth { get; set; } = new() { PermitLimit = 10, WindowInSeconds = 60 };
    }
}
