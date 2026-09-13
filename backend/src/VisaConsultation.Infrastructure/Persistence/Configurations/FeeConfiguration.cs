using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Infrastructure.Persistence.Configurations;

public class FeeConfiguration : IEntityTypeConfiguration<Fee>
{
    public void Configure(EntityTypeBuilder<Fee> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Key).IsRequired().HasMaxLength(100);
        builder.HasIndex(f => f.Key).IsUnique();
        builder.Property(f => f.Amount).HasPrecision(18, 2);
        builder.Property(f => f.Currency).IsRequired().HasMaxLength(3);
    }
}
