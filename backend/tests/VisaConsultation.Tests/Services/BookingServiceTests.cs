using Moq;
using VisaConsultation.Application.Common;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;
using VisaConsultation.Application.Services;
using VisaConsultation.Domain.Entities;
using VisaConsultation.Domain.Enums;
using Xunit;

namespace VisaConsultation.Tests.Services;

public class BookingServiceTests
{
    private const string EventUri = "https://api.calendly.com/scheduled_events/EVT1";

    private readonly Mock<IPaymentTransactionRepository> _transactionRepository = new();
    private readonly Mock<IBookedConsultationRepository> _consultationRepository = new();
    private readonly Mock<ISchedulingPlatformRepository> _schedulingPlatformRepository = new();
    private readonly Mock<ISchedulingProvider> _schedulingProvider = new();

    public BookingServiceTests()
    {
        _schedulingProvider.Setup(p => p.Name).Returns("Calendly");
        _schedulingPlatformRepository
            .Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new SchedulingPlatform { Id = Guid.NewGuid(), Name = "Calendly", IsActive = true });
    }

    private BookingService BuildService() => new(
        _transactionRepository.Object,
        _consultationRepository.Object,
        _schedulingPlatformRepository.Object,
        new[] { _schedulingProvider.Object });

    private void SetupScheduledEvent(ScheduledEventDetails details) =>
        _schedulingProvider
            .Setup(p => p.GetScheduledEventAsync(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(details);

    [Fact]
    public async Task GetSchedulingUrlAsync_DelegatesToProviderWithNormalizedContact()
    {
        SchedulingPrefill? captured = null;
        _schedulingProvider
            .Setup(p => p.GetBookingUrlAsync(It.IsAny<SchedulingPrefill>(), It.IsAny<CancellationToken>()))
            .Callback<SchedulingPrefill, CancellationToken>((prefill, _) => captured = prefill)
            .ReturnsAsync("https://calendly.test/book");

        var service = BuildService();
        var url = await service.GetSchedulingUrlAsync("  Guest Person  ", "  GUEST@Example.com ");

        Assert.NotNull(captured);
        Assert.Equal("Guest Person", captured!.Name);
        Assert.Equal("guest@example.com", captured.Email);
        Assert.Equal("https://calendly.test/book", url);
    }

    [Fact]
    public async Task GetSchedulingUrlAsync_NoActiveSchedulingPlatform_ThrowsNotFound()
    {
        _schedulingPlatformRepository.Setup(r => r.GetActiveAsync(It.IsAny<CancellationToken>())).ReturnsAsync((SchedulingPlatform?)null);
        var service = BuildService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetSchedulingUrlAsync("Guest", "guest@example.com"));
    }

    [Fact]
    public async Task ScheduleAsync_StoresPlatformReportedDetailsAsPendingPayment()
    {
        var startTime = new DateTime(2026, 9, 20, 15, 0, 0, DateTimeKind.Utc);
        SetupScheduledEvent(new ScheduledEventDetails("30 Minute Meeting", startTime, "Michael A", "Edited Name", "edited@example.com"));

        BookedConsultation? saved = null;
        _consultationRepository
            .Setup(r => r.AddAsync(It.IsAny<BookedConsultation>(), It.IsAny<CancellationToken>()))
            .Callback<BookedConsultation, CancellationToken>((c, _) => saved = c);

        var service = BuildService();
        await service.ScheduleAsync(new ScheduleConsultationRequest("Guest Person", "guest@example.com", EventUri, null));

        Assert.NotNull(saved);
        Assert.Equal("30 Minute Meeting", saved!.ConsultationType);
        Assert.Equal(startTime, saved.ScheduledAt);
        Assert.Equal("Michael A", saved.HostName);
        // Calendly's own record of the invitee wins over the values we prefilled.
        Assert.Equal("Edited Name", saved.InviteeName);
        Assert.Equal("edited@example.com", saved.InviteeEmail);
        Assert.Equal(ConsultationStatus.PendingPayment, saved.Status);
        Assert.Null(saved.PaymentReference);
    }

    [Fact]
    public async Task ScheduleAsync_FallsBackToFormContactWhenPlatformOmitsInvitee()
    {
        SetupScheduledEvent(new ScheduledEventDetails("30 Minute Meeting", DateTime.UtcNow, "Michael A", null, null));

        BookedConsultation? saved = null;
        _consultationRepository
            .Setup(r => r.AddAsync(It.IsAny<BookedConsultation>(), It.IsAny<CancellationToken>()))
            .Callback<BookedConsultation, CancellationToken>((c, _) => saved = c);

        var service = BuildService();
        await service.ScheduleAsync(new ScheduleConsultationRequest("Guest Person", "GUEST@example.com", EventUri, null));

        Assert.Equal("Guest Person", saved!.InviteeName);
        Assert.Equal("guest@example.com", saved.InviteeEmail);
    }

    [Fact]
    public async Task ScheduleAsync_SameEventUriTwice_ReusesExistingRowInsteadOfDuplicating()
    {
        var existing = new BookedConsultation { Id = Guid.NewGuid(), SchedulingEventUri = EventUri };
        _consultationRepository
            .Setup(r => r.GetBySchedulingEventUriAsync(EventUri, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var service = BuildService();
        var result = await service.ScheduleAsync(new ScheduleConsultationRequest("Guest", "guest@example.com", EventUri, null));

        Assert.Equal(existing.Id, result.ConsultationId);
        _consultationRepository.Verify(r => r.AddAsync(It.IsAny<BookedConsultation>(), It.IsAny<CancellationToken>()), Times.Never);
        _schedulingProvider.Verify(
            p => p.GetScheduledEventAsync(It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(PaymentStatus.Pending)]
    [InlineData(PaymentStatus.Failed)]
    public async Task ConfirmAsync_UnverifiedPayment_ThrowsUnauthorizedAndLeavesConsultationPending(PaymentStatus status)
    {
        var consultation = new BookedConsultation { Id = Guid.NewGuid(), Status = ConsultationStatus.PendingPayment };
        _consultationRepository.Setup(r => r.GetByIdAsync(consultation.Id, It.IsAny<CancellationToken>())).ReturnsAsync(consultation);
        _transactionRepository
            .Setup(r => r.GetByReferenceAsync("ref-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentTransaction { Id = Guid.NewGuid(), Reference = "ref-1", Status = status });

        var service = BuildService();

        await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
            service.ConfirmAsync(new ConfirmConsultationRequest(consultation.Id, "ref-1")));

        Assert.Equal(ConsultationStatus.PendingPayment, consultation.Status);
        _consultationRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ConfirmAsync_VerifiedPayment_MarksConfirmedAndLinksReference()
    {
        var consultation = new BookedConsultation { Id = Guid.NewGuid(), Status = ConsultationStatus.PendingPayment };
        _consultationRepository.Setup(r => r.GetByIdAsync(consultation.Id, It.IsAny<CancellationToken>())).ReturnsAsync(consultation);
        _transactionRepository
            .Setup(r => r.GetByReferenceAsync("ref-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentTransaction { Id = Guid.NewGuid(), Reference = "ref-1", Status = PaymentStatus.Success });

        var service = BuildService();
        await service.ConfirmAsync(new ConfirmConsultationRequest(consultation.Id, "ref-1"));

        Assert.Equal(ConsultationStatus.Confirmed, consultation.Status);
        Assert.Equal("ref-1", consultation.PaymentReference);
        Assert.NotNull(consultation.ConfirmedAt);
    }

    [Fact]
    public async Task ConfirmAsync_UnknownConsultation_ThrowsNotFound()
    {
        _consultationRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookedConsultation?)null);

        var service = BuildService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.ConfirmAsync(new ConfirmConsultationRequest(Guid.NewGuid(), "ref-1")));
    }

    [Fact]
    public async Task GetConfirmedConsultationsAsync_ReturnsOnlyConfirmedNewestSlotFirst()
    {
        var consultations = new List<BookedConsultation>
        {
            new() { Id = Guid.NewGuid(), InviteeName = "Older", ScheduledAt = new DateTime(2026, 9, 1, 10, 0, 0, DateTimeKind.Utc), Status = ConsultationStatus.Confirmed, PaymentReference = "r1" },
            new() { Id = Guid.NewGuid(), InviteeName = "Newer", ScheduledAt = new DateTime(2026, 9, 20, 10, 0, 0, DateTimeKind.Utc), Status = ConsultationStatus.Confirmed, PaymentReference = "r2" },
            new() { Id = Guid.NewGuid(), InviteeName = "Unpaid", ScheduledAt = new DateTime(2026, 9, 25, 10, 0, 0, DateTimeKind.Utc), Status = ConsultationStatus.PendingPayment },
        };
        _consultationRepository
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<BookedConsultation, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((System.Linq.Expressions.Expression<Func<BookedConsultation, bool>> predicate, CancellationToken _) =>
                consultations.Where(predicate.Compile()).ToList());

        var service = BuildService();
        var result = await service.GetConfirmedConsultationsAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Newer", result[0].InviteeName);
        Assert.Equal("Older", result[1].InviteeName);
    }
}
