using Microsoft.EntityFrameworkCore;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<ScoringFactor> ScoringFactors => Set<ScoringFactor>();
    public DbSet<ConsultationQuestion> ConsultationQuestions => Set<ConsultationQuestion>();
    public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
    public DbSet<EligibilityThreshold> EligibilityThresholds => Set<EligibilityThreshold>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<ConsultationSession> ConsultationSessions => Set<ConsultationSession>();
    public DbSet<ConsultationAnswer> ConsultationAnswers => Set<ConsultationAnswer>();
    public DbSet<ConsultationSubmissionLog> ConsultationSubmissionLogs => Set<ConsultationSubmissionLog>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();
    public DbSet<Rule> Rules => Set<Rule>();
    public DbSet<Fee> Fees => Set<Fee>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
    public DbSet<PaymentGateway> PaymentGateways => Set<PaymentGateway>();
    public DbSet<SchedulingPlatform> SchedulingPlatforms => Set<SchedulingPlatform>();
    public DbSet<BookedConsultation> BookedConsultations => Set<BookedConsultation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
