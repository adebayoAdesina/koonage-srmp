using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Srmp.Api.Entities;

namespace Srmp.Api.Data.Configurations
{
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
            builder.HasIndex(r => r.CreatedAt);

            // PostgreSQL xmin: two administrators changing the same request cannot overwrite each other
            builder.Property<uint>("Version").IsRowVersion();
        }
    }
}
