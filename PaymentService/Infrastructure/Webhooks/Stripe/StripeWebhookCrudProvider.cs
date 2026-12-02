using PaymentService.Application;
using PaymentService.Infrastructure.HttpClients.Payments;

namespace PaymentService.Infrastructure.Webhooks.Stripe;

public class StripeWebhookCrudProvider(IHttpClientFactory clientFactory) : IWebhookCrudProvider
{
    public async Task<bool> CreateWebhookUrl(string url)
    {
        var client = clientFactory.CreateClient(nameof(StripeHttpClient));
        using var content = JsonContent.Create(new
        {
            name = "Stripe Webhook",
            type = "webhook_endpoint",
            webhook_endpoint = new { url },
            event_payload = "snapshot",
            enabled_events = new[] { "charge.succeeded", "charge.pending", "checkout.session.completed"},
        });
        var request = await client.PostAsync("v2/core/event_destinations", content);
        request.EnsureSuccessStatusCode();
        return request.IsSuccessStatusCode;
    }
}
