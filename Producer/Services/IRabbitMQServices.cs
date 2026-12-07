namespace Producer.Services
{
    public interface IRabbitMQServices
    {
        public Task Publish<T>(T message);
    }
}
