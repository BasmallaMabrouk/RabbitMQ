using RabbitMQ.Client;
using Shared.Configrations;
using System.Text;


namespace Producer.Services
{
    public class RabbitMQServices : IRabbitMQServices
    {
        private readonly RabbitMQConfigration _rabbitMQConfigration;
        private readonly ConnectionFactory _Factory;
        public RabbitMQServices(RabbitMQConfigration rabbitMQConfigration)
        {
            _rabbitMQConfigration = rabbitMQConfigration;
            _Factory = new ConnectionFactory
            {
                HostName = _rabbitMQConfigration.Server,
                UserName = _rabbitMQConfigration.UserName,
                Password = _rabbitMQConfigration.Password
            };
        }
        public async Task Publish<T>(T message)
        {
           await using var connection = await _Factory.CreateConnectionAsync();
            await using var channel =
                await connection.CreateChannelAsync();
            await channel.QueueDeclareAsync(queue: _rabbitMQConfigration.QueueName,
                                 durable: false,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);
            var body = Encoding.UTF8.GetBytes(System.Text.Json.JsonSerializer.Serialize(message));
            await channel.BasicPublishAsync(
     exchange: "",
     routingKey: _rabbitMQConfigration.QueueName,
     body: body
 );
        }
     

    }
}
