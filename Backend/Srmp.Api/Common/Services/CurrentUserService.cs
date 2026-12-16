using System.Security.Claims;
using Srmp.Api.Attributes;

namespace Srmp.Api.Common.Interface
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
        string? IpAddress { get; }
        bool IsAuthenticated { get; }
        bool IsInRole(string role);
    }
}

namespace Srmp.Api.Common.Services
{
    [ScopedService]
    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : Srmp.Api.Common.Interface.ICurrentUserService
    {
        public string? UserId => httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        public string? IpAddress => httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
        public bool IsAuthenticated => httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public bool IsInRole(string role) => httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
    }
}
