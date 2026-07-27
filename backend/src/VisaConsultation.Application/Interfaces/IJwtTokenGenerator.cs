using VisaConsultation.Domain.Entities;

namespace VisaConsultation.Application.Interfaces;

public record GeneratedToken(string Token, DateTime ExpiresAt);

public interface IJwtTokenGenerator
{
    GeneratedToken GenerateToken(User user);
}
