using Producer.Services;
using Shared.Configrations;


var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// RabbitMQ Configuration
var rabbitMQConfiguration = builder.Configuration
    .GetSection("RabbitMQConfigration")
    .Get<RabbitMQConfigration>()
    ?? throw new InvalidOperationException(
        "RabbitMQ configuration is missing");

builder.Services.AddSingleton(rabbitMQConfiguration);
builder.Services.AddScoped<IRabbitMQServices, RabbitMQServices>();

var app = builder.Build();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
