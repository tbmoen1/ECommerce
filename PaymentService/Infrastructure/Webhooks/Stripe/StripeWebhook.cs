using System.Text.Json;
using PaymentService.Application;
using PaymentService.Infrastructure.Webhooks.Stripe.EventDtos;

namespace PaymentService.Infrastructure.Webhooks.Stripe;

public class StripeWebhook : IWebhook
{
    public async Task Handle(object eventData)
    {
        if (eventData is not JsonElement jsonElement)
        {
            return;
        }

        if (!jsonElement.TryGetProperty("type", out var typeElement))
        {
            return;
        }

        var type = typeElement.GetString();
        if (type is not null && type.StartsWith("checkout", StringComparison.OrdinalIgnoreCase))
        {
            var checkoutSessionEvent = jsonElement.Deserialize<CheckoutSessionEvent>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (checkoutSessionEvent is not null)
            {
                await HandleCheckoutSessionEvent(checkoutSessionEvent);
            }
        }
    }

    public async Task HandleCheckoutSessionEvent(CheckoutSessionEvent eventData)
    {
        Console.WriteLine(eventData.Type);
    }
}