namespace PaymentService.Application;

public interface IWebhookCrudProvider
{
    public Task<bool> CreateWebhookUrl(string url);
}