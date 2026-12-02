using PaymentService.Application;

namespace PaymentService.Api.Endpoints.Webhook;

public static class CreateWebhook
{
    public static void MapCreateWebhook(this IApplicationBuilder app, RouteGroupBuilder group)
    {
        group.MapPost("Webhook/Create", CreateWebhookAsync);
    }

    private static Task CreateWebhookAsync(string url, IWebhookCrudProvider webhookProvider)
    {
        webhookProvider.CreateWebhookUrl(url);
        return Task.CompletedTask;
    }
}