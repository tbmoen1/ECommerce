namespace PaymentService.Infrastructure.Webhooks.Stripe.EventDtos;

public class CheckoutSessionEvent
{
    public required string Type { get; set; }
}