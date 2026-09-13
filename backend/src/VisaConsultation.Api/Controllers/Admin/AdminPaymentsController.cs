using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

// Read-only by design — successful payments are a financial record and must never be editable
// or deletable from the admin UI. There are deliberately no POST/PUT/DELETE actions here.
[Route("api/admin/payments")]
[Authorize(Roles = "Admin")]
public class AdminPaymentsController(IPaymentService paymentService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AdminPaymentDto>>> GetAll(CancellationToken ct) =>
        Ok(await paymentService.GetSuccessfulPaymentsAsync(ct));

    [HttpGet("totals")]
    public async Task<ActionResult<List<PaymentTotalDto>>> GetTotals(CancellationToken ct) =>
        Ok(await paymentService.GetTotalsByCurrencyAsync(ct));
}
