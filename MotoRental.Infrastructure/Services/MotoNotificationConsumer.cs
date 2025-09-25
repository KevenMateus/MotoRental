using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MotoRental.Data.Context;
using MotoRental.Domain.Entities;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace MotoRental.Infrastructure.Services;

public class MotoNotificationConsumer : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MotoNotificationConsumer> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    public MotoNotificationConsumer(IServiceProvider serviceProvider, ILogger<MotoNotificationConsumer> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                HostName = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost",
                Port = int.Parse(Environment.GetEnvironmentVariable("RABBITMQ_PORT") ?? "5672"),
                UserName = Environment.GetEnvironmentVariable("RABBITMQ_USER") ?? "guest",
                Password = Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD") ?? "guest"
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare("moto.events", ExchangeType.Topic, durable: true);
            _channel.QueueDeclare("moto.registered", durable: true, exclusive: false, autoDelete: false);
            _channel.QueueBind("moto.registered", "moto.events", "moto.registered");

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                
                _logger.LogInformation("Received message: {Message}", message);

                try
                {
                    await ProcessMessageAsync(message);
                    _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message: {Message}", message);
                    _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
                }
            };

            _channel.BasicConsume(queue: "moto.registered", autoAck: false, consumer: consumer);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in MotoNotificationConsumer");
        }
    }

    private async Task ProcessMessageAsync(string message)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MotoRentalContext>();

        var messageData = JsonSerializer.Deserialize<MotoRegisteredMessage>(message);
        if (messageData == null)
        {
            _logger.LogWarning("Invalid message format: {Message}", message);
            return;
        }

        // Check if moto year is 2024
        if (messageData.Ano == 2024)
        {
            var notification = new MotoNotification(
                messageData.MotoId,
                $"Moto {messageData.Modelo} with plate {messageData.Placa} registered - Year 2024 special notification");

            await context.MotoNotifications.AddAsync(notification);
            await context.SaveChangesAsync();

            _logger.LogInformation("Created notification for 2024 moto: {MotoId}", messageData.MotoId);
        }
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }

    private record MotoRegisteredMessage(string MotoId, int Ano, string Modelo, string Placa, DateTime Timestamp);
}
