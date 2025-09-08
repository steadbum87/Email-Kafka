using Application.Interface;
using Infrastructure.Email;
using Infrastructure.Kafka;
using Kafka_And_Email.MiddleWares;
using Kafka_And_Email.Jobs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("SmtpSettings"));
builder.Services.Configure<KafkaSettings>(builder.Configuration.GetSection("Kafka"));

// Email business
builder.Services.AddScoped<IEmailBusiness, EmailBusiness>();

// Kafka producer/consumer
builder.Services.AddSingleton<IKafkaProducer>(_ =>
    new KafkaProducer(builder.Configuration["Kafka:BootstrapServers"] ?? "localhost:9092"));

builder.Services.AddSingleton<IKafkaConsumer>(sp =>
{
    var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
    var bootstrap = builder.Configuration["Kafka:BootstrapServers"] ?? "localhost:9092";
    return new KafkaConsumer(bootstrap, scopeFactory);
});

// Quartz job scheduler
builder.Services.AddQuartzConfiguration(builder.Configuration);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
