using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Srmp.Api.Entities;

namespace Srmp.Api.Data.Configurations
{
    public class RequestStatusHistoryConfiguration : IEntityTypeConfiguration<RequestStatusHistory>
    {
        public void Configure(EntityTypeBuilder<RequestStatusHistory> builder)
        {
            builder.HasKey(h => h.Id);
            builder.Property(h => h.Id).ValueGeneratedNever().HasMaxLength(64);
            builder.Property(h => h.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            builder.Property(h => h.ChangedByName).HasMaxLength(200).IsRequired();
            builder.Property(h => h.Note).HasMaxLength(500);

            builder.HasOne(h => h.ChangedBy)
                .WithMany()
                .HasForeignKey(h => h.ChangedById)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
