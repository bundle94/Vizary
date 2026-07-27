using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class EligibilityThresholdRepository(AppDbContext context)
    : Repository<EligibilityThreshold>(context), IEligibilityThresholdRepository;
