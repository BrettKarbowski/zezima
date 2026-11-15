
using System.Net;
using System.Net.Mail;

namespace Capstone2026.Server.Services
{
    public class GmailEmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public GmailEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendPasswordResetEmailAsync(string recipient, string resetUrl)
        {
            var emailAddress = _configuration["Gmail:Address"];
            var appPassword = _configuration["Gmail:AppPassword"];
            var fromName = _configuration["Gmail:FromName"] ?? "Zezima";

            if (string.IsNullOrWhiteSpace(emailAddress) ||
                string.IsNullOrWhiteSpace(appPassword))
            {
                throw new InvalidOperationException("Gmail SMTP credentials are not configured.");
            }

            using var message = new MailMessage();

            message.From = new MailAddress(emailAddress, fromName);
            message.To.Add(recipient);
            message.Subject = "Reset your Zezima password";

            var safeResetUrl = WebUtility.HtmlEncode(resetUrl);

            message.Body = $"""
            <h2>Password Reset</h2>
            <p>You requested a password reset for your Zezima account.</p>
            <p>Click the link below to choose a new password:</p>
            <p>
                <a href="{safeResetUrl}">Reset Password</a>
            </p>
            <p>If you did not request this, you can ignore this email.</p>
            """;

            message.IsBodyHtml = true;

            using var smtpClient = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(emailAddress, appPassword),

                EnableSsl = true,
                UseDefaultCredentials = false,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 30000
            };

            await smtpClient.SendMailAsync(message);
        }
    }
}