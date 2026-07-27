using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Infrastructure.Persistence.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(150);
        builder.HasIndex(c => c.Name).IsUnique();
        builder.Property(c => c.IsoCode).IsRequired().HasMaxLength(3);
        builder.Property(c => c.RiskCategory).HasConversion<string>().HasMaxLength(30);
    }
}
