namespace PaymentService.Application;

public interface IWebhook
{
    public Task Handle(object eventData);
}