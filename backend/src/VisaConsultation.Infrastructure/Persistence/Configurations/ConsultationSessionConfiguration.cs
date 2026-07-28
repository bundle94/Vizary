using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Infrastructure.Persistence.Configurations;

public class ConsultationSessionConfiguration : IEntityTypeConfiguration<ConsultationSession>
{
    public void Configure(EntityTypeBuilder<ConsultationSession> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Outcome).HasConversion<string>().HasMaxLength(30);

        builder.HasOne(s => s.User)
            .WithMany(u => u.ConsultationSessions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.OriginCountry)
            .WithMany()
            .HasForeignKey(s => s.OriginCountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.DestinationCountry)
            .WithMany()
            .HasForeignKey(s => s.DestinationCountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Answers)
            .WithOne(a => a.Session)
            .HasForeignKey(a => a.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ConsultationAnswerConfiguration : IEntityTypeConfiguration<ConsultationAnswer>
{
    public void Configure(EntityTypeBuilder<ConsultationAnswer> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasOne(a => a.Question)
            .WithMany()
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Option)
            .WithMany()
            .HasForeignKey(a => a.OptionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
