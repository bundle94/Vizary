using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers;

[Route("api/booking")]
[AllowAnonymous]
public class BookingController(IBookingService bookingService) : ApiControllerBase
{
    // Scheduling now happens before payment, so this is no longer gated on a verified payment.
    // The URL it returns is the partner's public scheduling page either way.
    [HttpGet("scheduling-url")]
    public async Task<ActionResult<BookingUrlResponse>> GetSchedulingUrl(
        [FromQuery] string fullName, [FromQuery] string email, CancellationToken ct) =>
        Ok(new BookingUrlResponse(await bookingService.GetSchedulingUrlAsync(fullName, email, ct)));

    [HttpPost("schedule")]
    public async Task<ActionResult<ScheduleConsultationResponse>> Schedule(ScheduleConsultationRequest request, CancellationToken ct) =>
        Ok(await bookingService.ScheduleAsync(request, ct));

    [HttpPost("confirm")]
    public async Task<IActionResult> Confirm(ConfirmConsultationRequest request, CancellationToken ct)
    {
        await bookingService.ConfirmAsync(request, ct);
        return NoContent();
    }
}
