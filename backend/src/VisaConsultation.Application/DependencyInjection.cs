using Microsoft.Extensions.DependencyInjection;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Application.Services;

namespace VisaConsultation.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<IScoringFactorService, ScoringFactorService>();
        services.AddScoped<IThresholdService, ThresholdService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IQuestionService, QuestionService>();
        services.AddScoped<IConsultationService, ConsultationService>();
        services.AddScoped<ITestimonialService, TestimonialService>();
        services.AddScoped<IRuleService, RuleService>();

        return services;
    }
}
