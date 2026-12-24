using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace Signoff.Approvals.Api.Services;

public class ApprovalEventPublisher(IConfiguration configuration)
{
    public async Task PublishCompletedAsync(Guid routeId)
    {
        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost"
        };

        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "approval-completed",
            durable: true,
            exclusive: false,
            autoDelete: false);

        var message = JsonSerializer.Serialize(new
        {
            Event = "ApprovalCompleted",
            RouteId = routeId,
            CompletedAt = DateTime.UtcNow
        });

        var body = Encoding.UTF8.GetBytes(message);

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: "approval-completed",
            body: body);
    }
}