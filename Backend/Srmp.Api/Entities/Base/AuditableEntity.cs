using NUlid;

namespace Srmp.Api.Entities.Base
{
    public interface IAuditableEntity
    {
        DateTimeOffset CreatedAt { get; set; }
        string? CreatedBy { get; set; }
        DateTimeOffset? UpdatedAt { get; set; }
        string? UpdatedBy { get; set; }
    }

    public abstract class BaseEntity
    {
        public string Id { get; set; } = Ulid.NewUlid().ToString();
    }

    public abstract class AuditableEntity : BaseEntity, IAuditableEntity
    {
        public DateTimeOffset CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
