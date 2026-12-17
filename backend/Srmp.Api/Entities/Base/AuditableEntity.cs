namespace Srmp.Api.Entities.Base
{
    public abstract class AuditableEntity : BaseEntity, IAuditableEntity
    {
        public DateTimeOffset CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
