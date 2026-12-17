using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Srmp.Api.Attributes;
using Srmp.Api.Common.Interface;
using Srmp.Api.Configurations;
using Srmp.Api.Entities;

namespace Srmp.Api.Common.Services
{
    [ScopedService]
    public class TokenService(IOptions<JwtSettings> jwtSettings, UserManager<User> userManager) : ITokenService
    {
        private readonly JwtSettings _jwtSettings = jwtSettings.Value;

        public async Task<string> GenerateAccessToken(User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserName!),
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Email, user.Email!),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in await userManager.GetRolesAsync(user))
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenMinutes),
                signingCredentials: new SigningCredentials(SigningKey(), SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string IssueRefreshToken(User user)
        {
            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            user.RefreshTokenHash = Hash(refreshToken);
            user.RefreshTokenExpiresAt = DateTimeOffset.UtcNow.AddDays(_jwtSettings.RefreshTokenDays);
            return refreshToken;
        }

        public bool IsRefreshTokenValid(User user, string refreshToken)
        {
            return user.RefreshTokenHash == Hash(refreshToken) && user.RefreshTokenExpiresAt > DateTimeOffset.UtcNow;
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var parameters = new TokenValidationParameters
            {
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = SigningKey(),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateLifetime = false
            };

            return new JwtSecurityTokenHandler().ValidateToken(token, parameters, out _);
        }

        private SymmetricSecurityKey SigningKey() => new(Encoding.UTF8.GetBytes(_jwtSettings.Secret));

        private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}
