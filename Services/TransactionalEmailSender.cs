using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Options;

namespace NGO.Services;

public interface ITransactionalEmailSender
{
    Task<EmailSendResult> SendAsync(string to, string subject, string body, string? htmlBody = null, CancellationToken cancellationToken = default);
}

public sealed class TransactionalEmailSender(
    IOptions<EmailOptions> settings,
    ILogger<TransactionalEmailSender> logger) : ITransactionalEmailSender
{
    public async Task<EmailSendResult> SendAsync(string to, string subject, string body, string? htmlBody = null, CancellationToken cancellationToken = default)
    {
        var options = settings.Value;
        if (!options.IsConfigured)
        {
            logger.LogInformation("Email to {Recipient} skipped because Email:Host or Email:From is not configured.", to);
            return new EmailSendResult(false, "Email delivery is not configured.");
        }

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(options.From!, options.FromName),
                Subject = subject,
                SubjectEncoding = Encoding.UTF8,
                Body = body,
                BodyEncoding = Encoding.UTF8,
                IsBodyHtml = false
            };
            message.To.Add(to);

            if (!string.IsNullOrWhiteSpace(htmlBody))
            {
                var htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, Encoding.UTF8, "text/html");
                message.AlternateViews.Add(htmlView);
            }

            using var client = new SmtpClient(options.Host, options.Port)
            {
                EnableSsl = options.UseSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 15000
            };

            if (!string.IsNullOrWhiteSpace(options.Username))
            {
                client.Credentials = new NetworkCredential(options.Username, options.Password);
            }

            await client.SendMailAsync(message, cancellationToken);
            logger.LogInformation("Email sent to {Recipient}: {Subject}", to, subject);
            return new EmailSendResult(true, null);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Email to {Recipient} could not be sent.", to);
            return new EmailSendResult(false, exception.Message);
        }
    }
}
