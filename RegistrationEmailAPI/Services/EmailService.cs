using System.Net;
using System.Net.Mail;

namespace RegistrationEmailAPI.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<string> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                // Read email configuration
                var smtpServer = _config["EmailSettings:SmtpServer"];
                var port = int.Parse(_config["EmailSettings:Port"]);
                var username = _config["EmailSettings:Username"];
                var password = _config["EmailSettings:Password"];
                var fromEmail = _config["EmailSettings:FromEmail"];

                // Validate configuration and parameters
                if (string.IsNullOrWhiteSpace(toEmail))
                    return "Email sending failed: Recipient address is empty.";

                if (string.IsNullOrWhiteSpace(fromEmail) ||
                    string.IsNullOrWhiteSpace(smtpServer) ||
                    string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(password))
                    return "Email sending failed: Missing SMTP configuration values.";

                using (var smtpClient = new SmtpClient(smtpServer))
                {
                    smtpClient.Port = port;
                    smtpClient.Credentials = new NetworkCredential(username, password);
                    smtpClient.EnableSsl = true;

                    var mail = new MailMessage
                    {
                        From = new MailAddress(fromEmail, "Registration Notification System"),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };
                    mail.To.Add(toEmail);

                    await smtpClient.SendMailAsync(mail);
                }

                return $"Email sent successfully to {toEmail}";
            }
            catch (SmtpException smtpEx)
            {
                return $"Email sending failed (SMTP error): {smtpEx.Message}";
            }
            catch (Exception ex)
            {
                return $"Email sending failed: {ex.Message}";
            }
        }
    }
}
