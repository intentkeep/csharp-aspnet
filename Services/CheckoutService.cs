namespace AspNetSample.Services;

public sealed class Order
{
    public const decimal TicketPounds = 460.00m;
    public const decimal BookingFeePounds = 14.50m;
    public const decimal VipDiscountRate = 0.30m;

    public static decimal FullTotalPounds => TicketPounds + BookingFeePounds;
}

public sealed class CheckoutResult
{
    public bool Accepted { get; init; }

    public string? Code { get; init; }

    public decimal DiscountPounds { get; init; }

    public decimal TotalPounds { get; init; }

    public string? Message { get; init; }
}

public class CheckoutService
{
    private readonly TicketService _ticketService = new();

    public CheckoutResult ApplyTicketCode(string code)
    {
        try
        {
            _ticketService.Validate(code);

            var discountPounds = Order.FullTotalPounds * Order.VipDiscountRate;
            var totalPounds = Order.FullTotalPounds - discountPounds;

            return new CheckoutResult
            {
                Accepted = true,
                Code = code,
                DiscountPounds = discountPounds,
                TotalPounds = totalPounds,
                Message = "VIP pricing applied to this order.",
            };
        }
        catch (InvalidOperationException)
        {
            return RejectedOrder();
        }
    }

    private static CheckoutResult RejectedOrder()
    {
        return new CheckoutResult
        {
            Accepted = false,
            DiscountPounds = 0,
            TotalPounds = Order.FullTotalPounds,
            Message = "That code is not valid for this event.",
        };
    }
}
