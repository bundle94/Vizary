using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Infrastructure.Persistence.Configurations;

public class RuleConfiguration : IEntityTypeConfiguration<Rule>
{
    public void Configure(EntityTypeBuilder<Rule> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Key).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Message).IsRequired().HasMaxLength(1000);

        builder.HasOne(r => r.ToCountry)
            .WithMany()
            .HasForeignKey(r => r.ToCountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.FromCountries)
            .WithMany()
            .UsingEntity(j => j.ToTable("RuleFromCountries"));
    }
}
