using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IEmailBusiness
    {
        Task SendLoginMessage (string email, string username);
        Task SendResetPasswordEmailAsync(string email, string username);

        Task SendNotificationAsync(string email, string message);

        Task SendEmailAsync(string to, string subject, string body);
    }
}
