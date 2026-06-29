// Infrastructure/Messaging/RabbitMQBus.cs
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using EnterpriseApp.Application.Interfaces;

namespace EnterpriseApp.Infrastructure.Messaging;

public class RabbitMQBus : IMessageBus
{
    private readonly RabbitMQSettings _settings;

    // O .NET injeta as configurações do appsettings de forma automática aqui
    public RabbitMQBus(IOptions<RabbitMQSettings> options)
    {
        _settings = options.Value;
    }

    public void Publish<T>(T message, string queueName)
    {
        var factory = new ConnectionFactory() 
        { 
            HostName = _settings.HostName,
            UserName = _settings.UserName,
            Password = _settings.Password
        };
        
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(queue: queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);

        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        channel.BasicPublish(exchange: "", routingKey: queueName, basicProperties: null, body: body);
    }
}
