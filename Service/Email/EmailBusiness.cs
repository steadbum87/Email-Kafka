using Application.Interface;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Infrastructure.Email
{
    public class EmailBusiness : IEmailBusiness
    {
        private readonly IConfiguration _configuration;

        public EmailBusiness(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                var smtpSettings = _configuration.GetSection("SmtpSettings");
                var smtpServer = smtpSettings["SmtpServer"];
                var smtpPort = int.Parse(smtpSettings["SmtpPort"]);
                var smtpUsername = smtpSettings["SmtpUsername"];
                var smtpPassword = smtpSettings["SmtpPassword"];

                using (var client = new SmtpClient(smtpServer, smtpPort))
                {
                    client.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
                    client.EnableSsl = true;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(smtpUsername),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(to); 

                    await client.SendMailAsync(mailMessage);
                }

                Console.WriteLine($"[EmailBusiness] Email sent to {to} ✅");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EmailBusiness] Failed to send email: {ex.Message}");
                throw;
            }
        }


        // Các method khác implement từ interface
        public Task SendLoginMessage(string email, string username)
        {
            return SendEmailAsync(email, "Login Successful", $"Hello {username}, you have logged in successfully!");
        }

        public Task SendResetPasswordEmailAsync(string email, string username)
        {
            return SendEmailAsync(email, "Reset Password", $"Hello {username}, here is your password reset link...");
        }

        public Task SendNotificationAsync(string email, string message)
        {
            return SendEmailAsync(email, "Notification", message);
        }
    }
}
