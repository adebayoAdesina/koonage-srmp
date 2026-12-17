namespace Srmp.Api.Features.Auth.Responses
{
    public class RefreshTokenDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public DateTimeOffset Expiration { get; set; }
    }
}
