using AspNetSample.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspNetSample.Controllers;

[ApiController]
[Route("api/checkout")]
public class CheckoutController : ControllerBase
{
    private readonly CheckoutService _checkoutService = new();

    [HttpPost("apply-code")]
    public IActionResult ApplyCode([FromBody] ApplyCodeRequest body)
    {
        var result = _checkoutService.ApplyTicketCode(body.Code);

        if (!result.Accepted)
        {
            return UnprocessableEntity(result);
        }

        return Ok(result);
    }
}

public record ApplyCodeRequest(string Code);
