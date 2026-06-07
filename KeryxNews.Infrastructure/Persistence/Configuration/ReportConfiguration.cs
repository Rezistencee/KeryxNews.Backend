using KeryxNews.Domain.Entities;
using KeryxNews.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KeryxNews.Infrastructure.Persistence.Configuration;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.TargetType)
            .IsRequired();

        builder.HasOne<AppIdentityUser>()
            .WithMany()
            .HasForeignKey(x => x.ReporterId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasIndex(x => new
        {
            x.ReporterId,
            x.TargetId,
            x.TargetType
        }).IsUnique();
    }
}