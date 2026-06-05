using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;

namespace Ecommerce510.Api.Utilities
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string message)
        {
            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("bahaa.test99@gmail.com", "aqkt xdso nxgy ndxm")
            };

            var mailMessage = new MailMessage(from: "bahaa.test99@gmail.com", to: email, subject, message)
            {
                IsBodyHtml = true
            }; 

            return client.SendMailAsync(mailMessage);
        }
    }
}
