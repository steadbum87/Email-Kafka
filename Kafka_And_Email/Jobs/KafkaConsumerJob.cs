using Application.Interface;
using Quartz;

namespace Kafka_And_Email.Jobs
{
    [DisallowConcurrentExecution]
    public class KafkaConsumerJob : IJob
    {
        private readonly IKafkaConsumer _kafkaConsumer;
        private readonly IConfiguration _config;
        private static bool _isRunning = false; 

        public KafkaConsumerJob(IKafkaConsumer kafkaConsumer, IConfiguration config)
        {
            _kafkaConsumer = kafkaConsumer;
            _config = config;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            if (_isRunning) return; 
            _isRunning = true;

            var topic = _config["Kafka:Topic"];
            var groupId = _config["Kafka:GroupId"];

            Console.WriteLine($"[KafkaConsumerJob] Starting continuous consumer for topic: {topic}, groupId: {groupId}");

            var cts = new CancellationTokenSource();

            await _kafkaConsumer.ConsumeAsync(topic, groupId, cts.Token);
        }
    }
}
