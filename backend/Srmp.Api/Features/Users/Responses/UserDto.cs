namespace Srmp.Api.Features.Users.Responses
{
    public class UserDto
    {
        public string Id { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public DateTimeOffset CreatedAt { get; set; }
    }
}
