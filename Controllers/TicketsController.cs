using AspNetSample.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspNetSample.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly TicketService _ticketService = new();

    [HttpPost("validate")]
    public IActionResult Validate([FromBody] TicketRequest body)
    {
        try
        {
            var status = _ticketService.Validate(body.Code);
            return Ok(new { status });
        }
        catch (InvalidOperationException error)
        {
            return UnprocessableEntity(new { error = error.Message });
        }
    }
}

public record TicketRequest(string Code);
