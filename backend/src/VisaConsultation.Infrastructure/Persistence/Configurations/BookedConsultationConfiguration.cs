using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Infrastructure.Persistence.Configurations;

public class BookedConsultationConfiguration : IEntityTypeConfiguration<BookedConsultation>
{
    public void Configure(EntityTypeBuilder<BookedConsultation> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.InviteeName).IsRequired().HasMaxLength(200);
        builder.Property(c => c.InviteeEmail).IsRequired().HasMaxLength(256);
        builder.Property(c => c.ConsultationType).IsRequired().HasMaxLength(200);
        builder.Property(c => c.HostName).HasMaxLength(200);
        builder.Property(c => c.SchedulingEventUri).IsRequired().HasMaxLength(500);
        builder.Property(c => c.PaymentReference).HasMaxLength(100);

        // Unique so a duplicate "event scheduled" message can never create a second row for the
        // same booked slot.
        builder.HasIndex(c => c.SchedulingEventUri).IsUnique();
    }
}
