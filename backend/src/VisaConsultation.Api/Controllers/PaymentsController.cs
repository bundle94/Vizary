using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisaConsultation.Application.DTOs;
using VisaConsultation.Application.Interfaces;

namespace VisaConsultation.Api.Controllers;

[Route("api/payments")]
[AllowAnonymous]
public class PaymentsController(IPaymentService paymentService) : ApiControllerBase
{
    [HttpPost("initialize")]
    public async Task<ActionResult<InitializePaymentResponse>> Initialize(InitializePaymentApiRequest request, CancellationToken ct) =>
        Ok(await paymentService.InitializeAsync(request, ct));

    [HttpPost("verify")]
    public async Task<ActionResult<VerifyPaymentResponse>> Verify(VerifyPaymentRequest request, CancellationToken ct) =>
        Ok(await paymentService.VerifyAsync(request.Reference, ct));
}
