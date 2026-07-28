using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class TestimonialRepository(AppDbContext context) : Repository<Testimonial>(context), ITestimonialRepository;
