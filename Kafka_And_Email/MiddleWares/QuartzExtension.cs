using Kafka_And_Email.Jobs;
using Quartz;

namespace Kafka_And_Email.MiddleWares
{
    public static class QuartzExtension
    {
        public static IServiceCollection AddQuartzConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddQuartz(q =>
            {
                // Cho phép Quartz dùng DI của Microsoft
                q.UseMicrosoftDependencyInjectionJobFactory();

                // Đăng ký KafkaConsumerJob
                var kafkaJobKey = new JobKey("KafkaConsumerJob");
                q.AddJob<KafkaConsumerJob>(opts => opts.WithIdentity(kafkaJobKey));

                // Trigger chạy mỗi 5 giây
                q.AddTrigger(opts => opts
                    .ForJob(kafkaJobKey)
                    .WithIdentity("KafkaConsumer-trigger")
                    .StartNow()
                    .WithSimpleSchedule(x => x
                        .WithIntervalInSeconds(5)
                        .RepeatForever())
                );
            });

            // cần cái này để Quartz chạy trong hosted service
            services.AddQuartzHostedService(opt => opt.WaitForJobsToComplete = true);

            return services;
        }
    }
}
