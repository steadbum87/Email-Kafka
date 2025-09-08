    using Application.Interface;
    using Microsoft.AspNetCore.Mvc;

    namespace Kafka_And_Email.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class TestMailController : ControllerBase
        {
            private readonly IEmailBusiness _emailBusiness;

            public TestMailController(IEmailBusiness emailBusiness)
            {
                _emailBusiness = emailBusiness;
            }

            [HttpPost("send")]
            public async Task<IActionResult> SendMail([FromQuery] string to)
            {
                await _emailBusiness.SendEmailAsync(
                    to,
                    "Test Email từ .NET",
                    "<h3>Xin chào!</h3><p>Email này được gửi thành công 🎉</p>"
                );

                return Ok("Email đã được gửi thành công!");
            }
        }
    }
