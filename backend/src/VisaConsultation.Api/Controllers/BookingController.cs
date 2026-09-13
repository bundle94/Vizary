using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers;

[Route("api/booking")]
[AllowAnonymous]
public class BookingController(IBookingService bookingService) : ApiControllerBase
{
    [HttpGet("scheduling-url")]
    public async Task<ActionResult<BookingUrlResponse>> GetSchedulingUrl([FromQuery] string reference, CancellationToken ct) =>
        Ok(new BookingUrlResponse(await bookingService.GetSchedulingUrlAsync(reference, ct)));
}
