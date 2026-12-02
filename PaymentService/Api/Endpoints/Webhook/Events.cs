using PaymentService.Application;

namespace PaymentService.Api.Endpoints.Webhook;

public static class Events
{
    public static void MapEventEndpoint(this IApplicationBuilder app, RouteGroupBuilder group)
    {
        group.MapPost("Event", HandleEvent);
    }

    private static async Task HandleEvent(object eventData, IWebhook webhook)
    {
        await webhook.Handle(eventData);
    }
}