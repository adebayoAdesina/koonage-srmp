using Srmp.Api.Enums;

namespace Srmp.Api.Features.Dashboard.Responses
{
    public record CategoryCountDto(RequestCategory Category, int Count);
}
