using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers.Admin;

[Route("api/admin/payment-gateways")]
[Authorize(Roles = "Admin")]
public class AdminPaymentGatewaysController(IPaymentGatewayService paymentGatewayService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PaymentGatewayDto>>> GetAll(CancellationToken ct) =>
        Ok(await paymentGatewayService.GetAllAsync(ct));

    [HttpPut("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        await paymentGatewayService.ActivateAsync(id, ct);
        return NoContent();
    }
}
