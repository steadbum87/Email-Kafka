using Application.Interface;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace Kafka_And_Email.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestProducerController : ControllerBase
    {
        private readonly IKafkaProducer _producer;
        private readonly IConfiguration _config;
        private readonly ILogger<TestProducerController> _logger;

        public TestProducerController(
            IKafkaProducer producer,
            IConfiguration config,
            ILogger<TestProducerController> logger)
        {
            _producer = producer;
            _config = config;
            _logger = logger;
        }

        /// <summary>
        /// Đăng ký user -> bắn event vào Kafka; Quartz consumer sẽ gửi mail chào mừng.
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserLogin payload, CancellationToken ct)
        {
            if (payload == null || string.IsNullOrWhiteSpace(payload.Email))
                return BadRequest("Email không được để trống.");

            var topic = _config["Kafka:Topic"] ?? "user-login";

            _logger.LogInformation("[Producer] Pushing register event to {Topic} for {Email}", topic, payload.Email);
            await _producer.ProduceAsync(topic, payload, ct);

            return Accepted(new
            {
                message = "Đăng ký thành công! Mail xác nhận sẽ được gửi trong giây lát.",
                topic,
                sentToKafka = true,
                user = new { payload.Email, payload.UserName }
            });
        }

        // (Tuỳ chọn) vẫn giữ endpoint login nếu bạn muốn test thêm
        [HttpPost("login")]
        public async Task<IActionResult> SendLogin([FromBody] UserLogin payload, CancellationToken ct)
        {
            var topic = _config["Kafka:Topic"] ?? "user-login";
            await _producer.ProduceAsync(topic, payload, ct);
            return Ok(new { topic, sent = true, payload });
        }
    }
}
