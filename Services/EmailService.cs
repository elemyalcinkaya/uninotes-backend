namespace UniNotes_backend.Services
{
    public interface IEmailService
    {
        Task SendContactNotificationAsync(string senderName, string senderEmail, string subject, string message);
    }

    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IConfiguration _configuration;
        private const string ADMIN_EMAIL = "22290419@ogrenci.ankara.edu.tr";

        public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task SendContactNotificationAsync(string senderName, string senderEmail, string subject, string message)
        {
            try
            {
                // TODO: Implement actual email sending using SMTP or email service
                // For now, just log the notification
                _logger.LogInformation($"[EMAIL NOTIFICATION] New contact message received");
                _logger.LogInformation($"From: {senderName} ({senderEmail})");
                _logger.LogInformation($"Subject: {subject}");
                _logger.LogInformation($"Message: {message}");
                _logger.LogInformation($"Admin notification sent to: {ADMIN_EMAIL}");

                // Example SMTP implementation (commented out):
                /*
                using var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(
                        _configuration["Email:Username"], 
                        _configuration["Email:Password"]
                    ),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("noreply@uninotes.com"),
                    Subject = $"New Contact Message: {subject}",
                    Body = $@"
                        <h2>New Contact Message Received</h2>
                        <p><strong>From:</strong> {senderName}</p>
                        <p><strong>Email:</strong> {senderEmail}</p>
                        <p><strong>Subject:</strong> {subject}</p>
                        <p><strong>Message:</strong></p>
                        <p>{message}</p>
                    ",
                    IsBodyHtml = true,
                };
                
                mailMessage.To.Add(ADMIN_EMAIL);
                await smtpClient.SendMailAsync(mailMessage);
                */

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email notification");
                // Don't throw - we don't want email failures to break the contact form
            }
        }
    }
}
