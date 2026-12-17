namespace Srmp.Api.Configurations
{
    public class RateLimitRule
    {
        public int PermitLimit { get; set; }
        public int WindowInSeconds { get; set; }
    }
}
