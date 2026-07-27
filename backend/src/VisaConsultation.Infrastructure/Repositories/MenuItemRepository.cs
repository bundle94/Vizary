using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Repositories;

public class MenuItemRepository(AppDbContext context) : Repository<MenuItem>(context), IMenuItemRepository;
