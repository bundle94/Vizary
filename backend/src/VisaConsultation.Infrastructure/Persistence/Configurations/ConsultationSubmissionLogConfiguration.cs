using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Infrastructure.Persistence.Configurations;

public class ConsultationSubmissionLogConfiguration : IEntityTypeConfiguration<ConsultationSubmissionLog>
{
    public void Configure(EntityTypeBuilder<ConsultationSubmissionLog> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.CompletedAt).IsRequired();
        builder.HasIndex(l => l.CompletedAt);

        builder.HasOne(l => l.OriginCountry)
            .WithMany()
            .HasForeignKey(l => l.OriginCountryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(l => l.DestinationCountry)
            .WithMany()
            .HasForeignKey(l => l.DestinationCountryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
