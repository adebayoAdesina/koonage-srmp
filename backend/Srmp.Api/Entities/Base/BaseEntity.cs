using NUlid;

namespace Srmp.Api.Entities.Base
{
    public abstract class BaseEntity
    {
        public string Id { get; set; } = Ulid.NewUlid().ToString();
    }
}
