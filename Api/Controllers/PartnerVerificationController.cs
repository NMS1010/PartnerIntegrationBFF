using Microsoft.AspNetCore.Mvc;
using PartnerIntegrationBFF.Api.Constants;
using PartnerIntegrationBFF.Application.Constants;

namespace PartnerIntegrationBFF.Api.Controllers;

[ApiController]
[Route(ApiRoutes.PartnerVerification)]
public sealed class PartnerVerificationController : ControllerBase
{
    [HttpGet(ApiRoutes.PartnerVerificationVerify)]
    public IActionResult Verify(string partnerId)
    {
        if (Random.Shared.NextDouble() < 0.3)
        {
            throw new TimeoutException(ApiErrorMessages.PartnerVerificationTimeout);
        }

        return Ok(new
        {
            partnerId,
            status = PartnerTransactionStatuses.Verified
        });
    }
}
