using Mapster;
using Srmp.Api.Entities;
using Srmp.Api.Features.Users.Responses;

namespace Srmp.Api.Features.Users.Mapping
{
    public sealed class UserMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // the role lives in the Identity tables, the repository fills it in
            config.NewConfig<User, UserDto>()
                .Ignore(destination => destination.Role);
        }
    }
}
