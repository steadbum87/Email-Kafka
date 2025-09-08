using Application.Interface;
using Confluent.Kafka;
using Domain.Entity;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace Infrastructure.Kafka
{
    public class KafkaConsumer : IKafkaConsumer
    {
        private readonly string _bootstrapServers;
        private readonly IServiceScopeFactory _scopeFactory;

        public KafkaConsumer(string bootstrapServers, IServiceScopeFactory scopeFactory)
        {
            _bootstrapServers = bootstrapServers;
            _scopeFactory = scopeFactory;
        }

//        // Consume 1 message rồi return
//        public async Task ConsumeOnceAsync(string topic, string groupId, CancellationToken cancellationToken = default)
//        {
//            var config = new ConsumerConfig
//            {
//                BootstrapServers = _bootstrapServers,
//                GroupId = groupId,
//                AutoOffsetReset = AutoOffsetReset.Earliest,
//                EnableAutoCommit = true
//            };

//            using var consumer = new ConsumerBuilder<string, string>(config).Build();
//            consumer.Subscribe(topic);

//            try
//            {
//                // Poll trong 1s, nếu có message thì xử lý
//                var cr = consumer.Consume(TimeSpan.FromSeconds(1));
//                if (cr != null)
//                {
//                    Console.WriteLine($"[Kafka] {topic} -> {cr.Message.Value}");

//                    var msg = JsonSerializer.Deserialize<UserLogin>(
//    cr.Message.Value,
//    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
//);

//                    if (msg != null)
//                    {
//                        using var scope = _scopeFactory.CreateScope();
//                        var email = scope.ServiceProvider.GetRequiredService<IEmailBusiness>();
//                        await ProcessMessage(topic, msg, email);
//                    }
//                    else
//                    {
//                        Console.WriteLine($"[Kafka] No message in topic {topic} at {DateTime.Now:HH:mm:ss}");
//                    }

//                    consumer.Commit(cr);
//                }
//            }
//            catch (ConsumeException ex)
//            {
//                Console.WriteLine($"[Kafka] Consume error: {ex.Error.Reason}");
//            }
//            finally
//            {
//                consumer.Close();
//            }
//        }
        public async Task ConsumeAsync(string topic, string groupId, CancellationToken cancellationToken = default)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = _bootstrapServers,
                GroupId = groupId,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true
            };

            using var consumer = new ConsumerBuilder<string, string>(config).Build();
            consumer.Subscribe(topic);

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    var cr = consumer.Consume(cancellationToken);
                    if (cr != null)
                    {
                        Console.WriteLine($"[Kafka] {topic} -> {cr.Message.Value}");

                        var msg = JsonSerializer.Deserialize<UserLogin>(
                            cr.Message.Value,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                        );

                        if (msg != null)
                        {
                            using var scope = _scopeFactory.CreateScope();
                            var email = scope.ServiceProvider.GetRequiredService<IEmailBusiness>();
                            await ProcessMessage(topic, msg, email);
                        }

                        consumer.Commit(cr);
                    }
                }
            }
            catch (ConsumeException ex)
            {
                Console.WriteLine($"[Kafka] Consume error: {ex.Error.Reason}");
            }
            finally
            {
                consumer.Close();
            }
        }

        private async Task ProcessMessage(string topic, UserLogin message, IEmailBusiness emailBusiness)
        {
            switch (topic)
            {
                case "user-login":
                    Console.WriteLine("[KafkaConsumer] Sending login email...");
                    await emailBusiness.SendLoginMessage(message.Email, message.UserName);
                    Console.WriteLine("[KafkaConsumer] Email sent ✅");
                    break;
                case "user-reset-password":
                    await emailBusiness.SendResetPasswordEmailAsync(message.Email, message.UserName);
                    break;
                case "user-notification":
                    await emailBusiness.SendNotificationAsync(message.Email, "Bạn có thông báo mới!");
                    break;
                case "email-topic":
                    await emailBusiness.SendNotificationAsync(message.Email, $"[Email-Topic] Hello {message.UserName}, bạn có mail mới!");
                    break;
                default:
                    Console.WriteLine($"[WARN] Unknown topic: {topic}");
                    break;
            }
        }
    }
}
