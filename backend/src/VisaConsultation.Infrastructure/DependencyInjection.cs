using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Infrastructure.Auth;
using VisaConsultation.Infrastructure.ExternalServices;
using VisaConsultation.Infrastructure.Persistence;
using VisaConsultation.Infrastructure.Repositories;

namespace VisaConsultation.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<ScoringServiceSettings>(configuration.GetSection(ScoringServiceSettings.SectionName));
        services.Configure<PaystackSettings>(configuration.GetSection(PaystackSettings.SectionName));
        services.Configure<FlutterwaveSettings>(configuration.GetSection(FlutterwaveSettings.SectionName));
        services.Configure<StripeSettings>(configuration.GetSection(StripeSettings.SectionName));
        services.Configure<CalendlySettings>(configuration.GetSection(CalendlySettings.SectionName));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IScoringFactorRepository, ScoringFactorRepository>();
        services.AddScoped<IConsultationQuestionRepository, ConsultationQuestionRepository>();
        services.AddScoped<IEligibilityThresholdRepository, EligibilityThresholdRepository>();
        services.AddScoped<IMenuItemRepository, MenuItemRepository>();
        services.AddScoped<IConsultationSessionRepository, ConsultationSessionRepository>();
        services.AddScoped<IConsultationSubmissionLogRepository, ConsultationSubmissionLogRepository>();
        services.AddScoped<ITestimonialRepository, TestimonialRepository>();
        services.AddScoped<IRuleRepository, RuleRepository>();
        services.AddScoped<IFeeRepository, FeeRepository>();
        services.AddScoped<IPaymentTransactionRepository, PaymentTransactionRepository>();
        services.AddScoped<IPaymentGatewayRepository, PaymentGatewayRepository>();
        services.AddScoped<ISchedulingPlatformRepository, SchedulingPlatformRepository>();
        services.AddScoped<IBookedConsultationRepository, BookedConsultationRepository>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddHttpClient<IScoringClient, ScoringServiceClient>();
        services.AddHttpClient<IPaymentProvider, PaystackPaymentProvider>();
        services.AddHttpClient<IPaymentProvider, FlutterwavePaymentProvider>();
        services.AddHttpClient<IPaymentProvider, StripePaymentProvider>();
        // HttpClient-backed now that reading a booked slot back requires Calendly's API.
        services.AddHttpClient<ISchedulingProvider, CalendlySchedulingProvider>();

        return services;
    }
}
