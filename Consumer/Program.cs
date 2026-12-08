
using Microsoft.Extensions.Configuration;
using Shared.Configrations;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Read RabbitMQ Configuration
var rabbitMQConfiguration = configuration
    .GetSection("RabbitMQConfigration")
    .Get<RabbitMQConfigration>()
    ?? throw new InvalidOperationException(
        "RabbitMQ configuration is missing");

// Create ConnectionFactory
var factory = new ConnectionFactory
{
    HostName = rabbitMQConfiguration.Server,
    UserName = rabbitMQConfiguration.UserName,
    Password = rabbitMQConfiguration.Password
};

// Create Connection
await using var connection = await factory.CreateConnectionAsync();

// Create Channel
await using var channel = await connection.CreateChannelAsync();

// Declare Queue
await channel.QueueDeclareAsync(
    queue: rabbitMQConfiguration.QueueName,
    durable: true,
    exclusive: false,
    autoDelete: false,
    arguments: null
);

// Create Consumer
var consumer = new AsyncEventingBasicConsumer(channel);

// Receive Message
consumer.ReceivedAsync += async (sender, eventArgs) =>
{
    var body = eventArgs.Body.ToArray();

    var message = Encoding.UTF8.GetString(body);

    Console.WriteLine($"Received Message: {message}");

    await channel.BasicAckAsync(
        deliveryTag: eventArgs.DeliveryTag,
        multiple: false
    );
};

// Start Consuming
await channel.BasicConsumeAsync(
    queue: rabbitMQConfiguration.QueueName,
    autoAck: false,
    consumer: consumer
);

Console.WriteLine("Consumer is waiting for messages...");

await Task.Delay(Timeout.Infinite);
