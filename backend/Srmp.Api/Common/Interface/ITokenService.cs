using System.Security.Claims;
using Srmp.Api.Entities;

namespace Srmp.Api.Common.Interface
{
    public interface ITokenService
    {
        Task<string> GenerateAccessToken(User user);
        // returns the token for the caller and stores its hash on the user; the caller saves the user
        string IssueRefreshToken(User user);
        bool IsRefreshTokenValid(User user, string refreshToken);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
