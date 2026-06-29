// Infrastructure/Messaging/RabbitMQSettings.cs
namespace EnterpriseApp.Infrastructure.Messaging;

public class RabbitMQSettings
{
    public string HostName { get; set; } = "localhost";
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
}
