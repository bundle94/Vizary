using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Infrastructure.Persistence.Configurations;

public class EligibilityThresholdConfiguration : IEntityTypeConfiguration<EligibilityThreshold>
{
    public void Configure(EntityTypeBuilder<EligibilityThreshold> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Outcome).HasConversion<string>().HasMaxLength(30);
        builder.Property(t => t.Label).IsRequired().HasMaxLength(100);
    }
}
