namespace Capstone2026.Server.Services
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string recipient, string resetUrl);
    }
}
