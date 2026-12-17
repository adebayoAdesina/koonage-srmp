namespace Srmp.Api.Features.Users.Responses
{
    // Open counts assigned requests that are not yet Resolved
    public record TeamMemberDto(string Id, string FullName, string Email, int Open, int Resolved);
}
