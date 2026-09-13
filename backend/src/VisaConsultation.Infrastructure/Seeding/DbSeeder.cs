using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;
using VisaConsultation.Infrastructure.Persistence;

namespace VisaConsultation.Infrastructure.Seeding;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher, IConfiguration configuration)
    {
        await SeedAdminAsync(context, passwordHasher, configuration);
        await SeedCountriesAsync(context);
        await SeedScoringFactorsAsync(context);
        await SeedThresholdsAsync(context);
        await SeedQuestionsAsync(context);
        await SeedMenuAsync(context);
        await SeedTestimonialsAsync(context);
        await SeedFeesAsync(context);
        await SeedPaymentGatewaysAsync(context);
        await SeedSchedulingPlatformsAsync(context);
        await context.SaveChangesAsync();
    }

    private static async Task SeedAdminAsync(AppDbContext context, IPasswordHasher passwordHasher, IConfiguration configuration)
    {
        if (await context.Users.AnyAsync(u => u.Role == UserRole.Admin)) return;

        var email = configuration["SeedAdmin:Email"] ?? "admin@visaconsult.local";
        var password = configuration["SeedAdmin:Password"] ?? "Admin@12345";
        var fullName = configuration["SeedAdmin:FullName"] ?? "Platform Admin";

        context.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Email = email.ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(password),
            FullName = fullName,
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });
    }

    private static async Task SeedCountriesAsync(AppDbContext context)
    {
        if (await context.Countries.AnyAsync()) return;

        var countries = new (string Name, string Iso, CountryRiskCategory Risk)[]
        {
            ("Syria", "SY", CountryRiskCategory.War),
            ("Yemen", "YE", CountryRiskCategory.War),
            ("Afghanistan", "AF", CountryRiskCategory.War),
            ("Ukraine", "UA", CountryRiskCategory.War),
            ("Venezuela", "VE", CountryRiskCategory.EconomicallyUnstable),
            ("Zimbabwe", "ZW", CountryRiskCategory.EconomicallyUnstable),
            ("Lebanon", "LB", CountryRiskCategory.EconomicallyUnstable),
            ("United States", "US", CountryRiskCategory.None),
            ("United Kingdom", "GB", CountryRiskCategory.None),
            ("Canada", "CA", CountryRiskCategory.None),
            ("Ireland", "IE", CountryRiskCategory.None),
            ("Germany", "DE", CountryRiskCategory.None),
            ("Nigeria", "NG", CountryRiskCategory.None),
            ("India", "IN", CountryRiskCategory.None),
            ("Philippines", "PH", CountryRiskCategory.None)
        };

        context.Countries.AddRange(countries.Select(c => new Country
        {
            Id = Guid.NewGuid(),
            Name = c.Name,
            IsoCode = c.Iso,
            RiskCategory = c.Risk
        }));
    }

    private static async Task SeedScoringFactorsAsync(AppDbContext context)
    {
        // Per-key upsert (not a single "any row exists" bail-out) so this also backfills
        // the split-out factors for databases seeded before they existed.
        await UpsertScoringFactorAsync(context, "FLAGGED_COUNTRY_WAR", "Applicant's country of origin is affected by war or armed conflict", -10);
        await UpsertScoringFactorAsync(context, "FLAGGED_COUNTRY_ECONOMICALLY_UNSTABLE", "Applicant's country of origin is economically unstable", -5);
        await UpsertScoringFactorAsync(context, "FLAGGED_COUNTRY_SANCTIONED", "Applicant's country of origin is under sanctions", -15);

        // Retire the old combined factor this replaces.
        var legacy = await context.ScoringFactors.FirstOrDefaultAsync(f => f.Key == "FLAGGED_COUNTRY");
        if (legacy is not null)
        {
            context.ScoringFactors.Remove(legacy);
        }
    }

    private static async Task UpsertScoringFactorAsync(AppDbContext context, string key, string description, int pointsImpact)
    {
        if (await context.ScoringFactors.AnyAsync(f => f.Key == key)) return;

        context.ScoringFactors.Add(new ScoringFactor
        {
            Id = Guid.NewGuid(),
            Key = key,
            Description = description,
            PointsImpact = pointsImpact,
            IsActive = true
        });
    }

    private static async Task SeedThresholdsAsync(AppDbContext context)
    {
        if (await context.EligibilityThresholds.AnyAsync()) return;

        context.EligibilityThresholds.AddRange(
            new EligibilityThreshold { Id = Guid.NewGuid(), MinScore = 70, MaxScore = 100, Outcome = EligibilityOutcome.Eligible, Label = "Likely Eligible" },
            new EligibilityThreshold { Id = Guid.NewGuid(), MinScore = 40, MaxScore = 69, Outcome = EligibilityOutcome.Conditional, Label = "Conditional — Further Review Recommended" },
            new EligibilityThreshold { Id = Guid.NewGuid(), MinScore = 0, MaxScore = 39, Outcome = EligibilityOutcome.NotEligible, Label = "Not Currently Eligible" }
        );
    }

    private static async Task SeedQuestionsAsync(AppDbContext context)
    {
        if (await context.ConsultationQuestions.AnyAsync()) return;

        AddQuestion(context, "What is your current employment status?", 1,
            ("Employed full-time", 15), ("Self-employed / business owner", 12), ("Employed part-time", 10), ("Unemployed", -10));

        AddQuestion(context, "Have you traveled internationally before?", 2,
            ("Yes, I have traveled internationally before", 15), ("No, I have never traveled internationally", -10));

        AddQuestion(context, "Do you have sufficient funds to cover your trip?", 3,
            ("Yes, I can prove sufficient funds for the entire trip", 20), ("I have partial funds", 8), ("No, I do not have sufficient funds", -5));

        AddQuestion(context, "What ties do you have to your home country (family, property, job)?", 4,
            ("Strong ties (property, family, stable job)", 15), ("Some ties", 7), ("No significant ties", -5));

        AddQuestion(context, "How clear and well-documented is the purpose of your visit?", 5,
            ("Clear, documented purpose (itinerary, invitation, etc.)", 15), ("Vague or undocumented purpose", 3));

        AddQuestion(context, "Do you have a valid sponsor or invitation letter?", 6,
            ("Yes, I have a valid sponsor/invitation letter", 10), ("No sponsor or invitation letter", 0));

        AddQuestion(context, "What is your highest level of education?", 7,
            ("Bachelor's degree or higher", 10), ("High school diploma", 5), ("No formal education", 0));
    }

    private static void AddQuestion(AppDbContext context, string text, int order, params (string Label, int Score)[] options)
    {
        var question = new ConsultationQuestion
        {
            Id = Guid.NewGuid(),
            Text = text,
            DisplayOrder = order,
            IsActive = true
        };

        for (var i = 0; i < options.Length; i++)
        {
            question.Options.Add(new QuestionOption
            {
                Id = Guid.NewGuid(),
                QuestionId = question.Id,
                Label = options[i].Label,
                ScoreValue = options[i].Score,
                DisplayOrder = i + 1
            });
        }

        context.ConsultationQuestions.Add(question);
    }

    private static async Task SeedMenuAsync(AppDbContext context)
    {
        if (await context.MenuItems.AnyAsync()) return;

        context.MenuItems.AddRange(
            new MenuItem { Id = Guid.NewGuid(), Label = "Home", Path = "/", Icon = "Home", DisplayOrder = 1, IsActive = true, VisibleToRoles = MenuVisibility.All },
            new MenuItem { Id = Guid.NewGuid(), Label = "Consultation", Path = "/consultation", Icon = "ClipboardList", DisplayOrder = 2, IsActive = true, VisibleToRoles = MenuVisibility.All },
            new MenuItem { Id = Guid.NewGuid(), Label = "My Results", Path = "/my-results", Icon = "History", DisplayOrder = 3, IsActive = true, VisibleToRoles = MenuVisibility.Member },
            new MenuItem { Id = Guid.NewGuid(), Label = "Admin", Path = "/admin", Icon = "Settings", DisplayOrder = 4, IsActive = true, VisibleToRoles = MenuVisibility.Admin },
            new MenuItem { Id = Guid.NewGuid(), Label = "Login", Path = "/login", Icon = "LogIn", DisplayOrder = 5, IsActive = true, VisibleToRoles = MenuVisibility.Guest },
            new MenuItem { Id = Guid.NewGuid(), Label = "Register", Path = "/register", Icon = "UserPlus", DisplayOrder = 6, IsActive = true, VisibleToRoles = MenuVisibility.Guest }
        );
    }

    private static async Task SeedTestimonialsAsync(AppDbContext context)
    {
        if (await context.Testimonials.AnyAsync()) return;

        var testimonials = new (string Author, string Message)[]
        {
            ("Amaka O.", "The consultation took five minutes and told me exactly where I stood before I paid a lawyer a cent. My score matched what an immigration consultant later confirmed."),
            ("David K.", "I liked that it showed me exactly which answers were hurting my score. I fixed my documentation gaps before applying and got approved."),
            ("Priya S.", "Straightforward and honest — it didn't sugarcoat my chances, which saved me months of wasted preparation for the wrong country."),
            ("Miguel R.", "Being able to save my results and compare a few different destination countries side by side made the whole planning process so much less stressful."),
            ("Fatima A.", "As a first-time applicant I had no idea what mattered. The breakdown chart made it obvious what to work on first.")
        };

        var order = 1;
        context.Testimonials.AddRange(testimonials.Select(t => new Testimonial
        {
            Id = Guid.NewGuid(),
            AuthorName = t.Author,
            Message = t.Message,
            DisplayOrder = order++,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        }));
    }

    private static async Task SeedFeesAsync(AppDbContext context)
    {
        // Per-key upsert (not a single "any row exists" bail-out) so new fees introduced later
        // also backfill into databases seeded before they existed.
        await UpsertFeeAsync(context, "ONE_ON_ONE_CONSULTATION_FEE", 100.00m, "USD");
    }

    private static async Task UpsertFeeAsync(AppDbContext context, string key, decimal amount, string currency)
    {
        if (await context.Fees.AnyAsync(f => f.Key == key)) return;

        context.Fees.Add(new Fee
        {
            Id = Guid.NewGuid(),
            Key = key,
            Amount = amount,
            Currency = currency,
            IsActive = true
        });
    }

    private static async Task SeedPaymentGatewaysAsync(AppDbContext context)
    {
        // Per-name upsert (not a single "any row exists" bail-out) so a new gateway introduced
        // later — once a matching IPaymentProvider is registered — also backfills into databases
        // seeded before it existed. Paystack stays the default active gateway; new ones seed inactive
        // so switching to them is always a deliberate admin action, not a silent behavior change.
        await UpsertPaymentGatewayAsync(context, "Paystack", isActive: true);
        await UpsertPaymentGatewayAsync(context, "Flutterwave", isActive: false);
        // Stripe is routed to automatically by currency (see PaymentService), never admin-activated —
        // seeded as non-selectable so the admin page can list it without a radio option.
        await UpsertPaymentGatewayAsync(context, "Stripe", isActive: false, isSelectable: false);
    }

    private static async Task UpsertPaymentGatewayAsync(AppDbContext context, string name, bool isActive, bool isSelectable = true)
    {
        if (await context.PaymentGateways.AnyAsync(g => g.Name == name)) return;

        context.PaymentGateways.Add(new PaymentGateway { Id = Guid.NewGuid(), Name = name, IsActive = isActive, IsSelectable = isSelectable });
    }

    private static async Task SeedSchedulingPlatformsAsync(AppDbContext context)
    {
        if (await context.SchedulingPlatforms.AnyAsync(p => p.Name == "Calendly")) return;

        context.SchedulingPlatforms.Add(new SchedulingPlatform { Id = Guid.NewGuid(), Name = "Calendly", IsActive = true });
    }
}
