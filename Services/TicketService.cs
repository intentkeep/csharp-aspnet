namespace AspNetSample.Services;

public class TicketService
{
    public const int TicketValidityHours = 24;

    public string Validate(string code)
    {
        if (code != "VIP-2026")
        {
            throw new InvalidOperationException("INVALID_TICKET");
        }
        return "VALID";
    }
}
