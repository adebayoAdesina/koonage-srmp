using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Srmp.Api.Entities;
using Srmp.Api.Entities.Base;

namespace Srmp.Api.Data.Configurations
{
    public abstract class AuditableEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : AuditableEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever().HasMaxLength(64);
            builder.Property(e => e.CreatedBy).HasMaxLength(100);
            builder.Property(e => e.UpdatedBy).HasMaxLength(100);
        }
    }

    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
            builder.Property(u => u.LastName).HasMaxLength(100).IsRequired();
        }
    }

    public class ServiceRequestConfiguration : AuditableEntityConfiguration<ServiceRequest>
    {
        public override void Configure(EntityTypeBuilder<ServiceRequest> builder)
        {
            base.Configure(builder);

            builder.Property(r => r.Title).HasMaxLength(120).IsRequired();
            builder.Property(r => r.Description).HasMaxLength(4000).IsRequired();
            builder.Property(r => r.Category).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(r => r.Priority).HasConversion<string>().HasMaxLength(20).IsRequired();
            builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

            builder.HasOne(r => r.Customer)
                .WithMany()
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.AssignedTo)
                .WithMany()
                .HasForeignKey(r => r.AssignedToId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(r => r.History)
                .WithOne(h => h.ServiceRequest)
                .HasForeignKey(h => h.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(r => r.CustomerId);
            builder.HasIndex(r => r.Status);
        }
    }

    public class RequestStatusHistoryConfiguration : IEntityTypeConfiguration<RequestStatusHistory>
    {
        public void Configure(EntityTypeBuilder<RequestStatusHistory> builder)
        {
            builder.HasKey(h => h.Id);
            builder.Property(h => h.Id).ValueGeneratedNever().HasMaxLength(64);
            builder.Property(h => h.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            builder.Property(h => h.ChangedById).HasMaxLength(64).IsRequired();
            builder.Property(h => h.ChangedByName).HasMaxLength(200).IsRequired();
            builder.Property(h => h.Note).HasMaxLength(500);
        }
    }
}
