using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Infrastructure.Persistence.Configurations;

public class ScoringFactorConfiguration : IEntityTypeConfiguration<ScoringFactor>
{
    public void Configure(EntityTypeBuilder<ScoringFactor> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Key).IsRequired().HasMaxLength(100);
        builder.HasIndex(f => f.Key).IsUnique();
        builder.Property(f => f.Description).HasMaxLength(500);
    }
}
