using VisaConsultation.Application.Common;
using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Application.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
}

public interface ICountryRepository : IRepository<Country>
{
}

public interface IScoringFactorRepository : IRepository<ScoringFactor>
{
    Task<ScoringFactor?> GetByKeyAsync(string key, CancellationToken ct = default);
}

public interface IConsultationQuestionRepository : IRepository<ConsultationQuestion>
{
    Task<List<ConsultationQuestion>> GetActiveWithOptionsAsync(CancellationToken ct = default);
    Task<List<ConsultationQuestion>> GetActiveWithOptionsForCountryAsync(Guid countryId, CancellationToken ct = default);
    Task<List<ConsultationQuestion>> GetAllWithOptionsAsync(CancellationToken ct = default);
    Task<ConsultationQuestion?> GetByIdWithOptionsAsync(Guid id, CancellationToken ct = default);
}

public interface IEligibilityThresholdRepository : IRepository<EligibilityThreshold>
{
}

public interface IMenuItemRepository : IRepository<MenuItem>
{
}

public interface IConsultationSessionRepository : IRepository<ConsultationSession>
{
    Task<List<ConsultationSession>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<ConsultationSession?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<List<ConsultationSession>> GetAllWithDetailsAsync(CancellationToken ct = default);
}

public interface IConsultationSubmissionLogRepository : IRepository<ConsultationSubmissionLog>
{
    Task<List<ConsultationSubmissionLog>> GetAllWithCountriesAsync(CancellationToken ct = default);
    Task<int> CountGuestAsync(CancellationToken ct = default);
}

public interface ITestimonialRepository : IRepository<Testimonial>
{
}

public interface IRuleRepository : IRepository<Rule>
{
    Task<List<Rule>> GetActiveWithCountriesAsync(CancellationToken ct = default);
    Task<List<Rule>> GetAllWithCountriesAsync(CancellationToken ct = default);
    Task<Rule?> GetByIdWithCountriesAsync(Guid id, CancellationToken ct = default);
    Task<Rule?> FindMatchingActiveRuleAsync(Guid originCountryId, Guid destinationCountryId, CancellationToken ct = default);
}

public interface IFeeRepository : IRepository<Fee>
{
    Task<Fee?> GetByKeyAsync(string key, CancellationToken ct = default);
}

public interface IPaymentTransactionRepository : IRepository<PaymentTransaction>
{
    Task<PaymentTransaction?> GetByReferenceAsync(string reference, CancellationToken ct = default);
}

public interface IPaymentGatewayRepository : IRepository<PaymentGateway>
{
    Task<PaymentGateway?> GetActiveAsync(CancellationToken ct = default);
}

public interface ISchedulingPlatformRepository : IRepository<SchedulingPlatform>
{
    Task<SchedulingPlatform?> GetActiveAsync(CancellationToken ct = default);
}

public interface IBookedConsultationRepository : IRepository<BookedConsultation>
{
    Task<BookedConsultation?> GetBySchedulingEventUriAsync(string eventUri, CancellationToken ct = default);
}
