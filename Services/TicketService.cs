namespace AspNetSample.Services;

public class TicketService
{
    public const int TicketValidityHours = 24;

    public string Validate(string code)
    {
        return "VALID";
    }
}
