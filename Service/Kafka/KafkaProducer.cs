using Application.Interface;
using Confluent.Kafka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.Kafka
{
    public class KafkaProducer : IKafkaProducer, IDisposable
    {
        private readonly IProducer<string, string> _producer;

        public KafkaProducer(string bootstrapServers)
        {
            var config = new ProducerConfig { BootstrapServers = bootstrapServers };
            _producer = new ProducerBuilder<string, string>(config).Build();
        }

        public async Task ProduceAsync<T>(string topic, T message, CancellationToken cancellationToken = default)
        {
            var payload = JsonSerializer.Serialize(message);
            var msg = new Message<string, string> { Key = Guid.NewGuid().ToString(), Value = payload };
            var dr = await _producer.ProduceAsync(topic, msg, cancellationToken);
            Console.WriteLine($"[Kafka] Produced to {dr.TopicPartitionOffset}");
        }

        public void Dispose() => _producer?.Dispose();
    }
}
