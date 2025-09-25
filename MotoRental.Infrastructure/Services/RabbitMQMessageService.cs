using Microsoft.Extensions.Logging;
using MotoRental.Domain.Interfaces.Services;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace MotoRental.Infrastructure.Services;

public class RabbitMQMessageService : IMessageService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQMessageService> _logger;

    public RabbitMQMessageService(ILogger<RabbitMQMessageService> logger)
    {
        _logger = logger;
        
        var factory = new ConnectionFactory
        {
            HostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost",
            Port = int.Parse(Environment.GetEnvironmentVariable("RABBITMQ_PORT") ?? "5672"),
            UserName = Environment.GetEnvironmentVariable("RABBITMQ_USER") ?? "guest",
            Password = Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD") ?? "guest"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Declare exchange and queue for moto notifications
        _channel.ExchangeDeclare("moto.events", ExchangeType.Topic, durable: true);
        _channel.QueueDeclare("moto.registered", durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind("moto.registered", "moto.events", "moto.registered");
    }

    public async Task PublishMotoRegisteredAsync(string motoId, int ano, string modelo, string placa)
    {
        try
        {
            var message = new
            {
                MotoId = motoId,
                Ano = ano,
                Modelo = modelo,
                Placa = placa,
                Timestamp = DateTime.UtcNow
            };

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;

            await Task.Run(() =>
            {
                _channel.BasicPublish(
                    exchange: "moto.events",
                    routingKey: "moto.registered",
                    basicProperties: properties,
                    body: body);
            });

            _logger.LogInformation("Published moto registered event for moto {MotoId}", motoId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing moto registered event for moto {MotoId}", motoId);
            throw;
        }
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        _channel?.Dispose();
        _connection?.Dispose();
    }
}
