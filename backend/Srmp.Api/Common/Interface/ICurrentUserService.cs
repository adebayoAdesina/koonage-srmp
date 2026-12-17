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
