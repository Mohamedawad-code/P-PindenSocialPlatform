using PåPindenSocialPlatform.Interface;

namespace PåPindenSocialPlatform.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(ILogger<EmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string toEmail, string subject, string body)
        {
            // No real email is sent yet. The message is written to the Output window,
            // so you can copy the confirmation link from there while developing.
            _logger.LogInformation("Email to {ToEmail}. Subject: {Subject}. Body: {Body}", toEmail, subject, body);

            return Task.CompletedTask;
        }
    }
}