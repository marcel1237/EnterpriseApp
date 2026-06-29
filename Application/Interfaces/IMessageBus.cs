namespace EnterpriseApp.Application.Interfaces;

public interface IMessageBus
{
    void Publish<T>(T message, string queueName);
}