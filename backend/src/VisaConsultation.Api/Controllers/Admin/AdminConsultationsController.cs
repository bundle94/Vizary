using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

// Read-only by design — a booked, paid-for consultation is a record of what a customer bought.
// There are deliberately no POST/PUT/DELETE actions here, matching AdminPaymentsController.
[Route("api/admin/consultations")]
[Authorize(Roles = "Admin")]
public class AdminConsultationsController(IBookingService bookingService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AdminConsultationDto>>> GetAll(CancellationToken ct) =>
        Ok(await bookingService.GetConfirmedConsultationsAsync(ct));
}
