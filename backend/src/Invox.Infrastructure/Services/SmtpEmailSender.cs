using System.Net;
using System.Net.Mail;
using Invox.Application.Common.Constants;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Invox.Infrastructure.Services;

public class SmtpEmailSender : IEmailSender
{
    private readonly EmailOptions _options;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<EmailOptions> options, ILogger<SmtpEmailSender> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public bool IsConfigured =>
        (!string.IsNullOrWhiteSpace(_options.SmtpHost) && (!string.IsNullOrWhiteSpace(_options.Username) || _options.AllowAnonymousSmtp || _options.SmtpHost.Equals("localhost", StringComparison.OrdinalIgnoreCase) || _options.SmtpHost == "127.0.0.1")) ||
        !string.IsNullOrWhiteSpace(_options.PickupDirectory);

    public async Task SendEmailAsync(
        string recipient,
        string subject,
        string htmlBody,
        string plainTextBody,
        CancellationToken cancellationToken = default)
    {
        if (!IsConfigured)
        {
            _logger.LogWarning("SMTP delivery is not configured. Outbox delivery deferred for recipient {Recipient}.", recipient);
            throw new InvalidOperationException("SMTP host and credentials or PickupDirectory are not configured.");
        }

        using var message = new MailMessage
        {
            From = new MailAddress(_options.FromAddress, _options.FromName),
            Subject = subject,
            Body = plainTextBody,
            IsBodyHtml = false
        };

        message.To.Add(new MailAddress(recipient));

        // Attach rich HTML alternate view
        var htmlView = AlternateView.CreateAlternateViewFromString(htmlBody, null, "text/html");
        message.AlternateViews.Add(htmlView);

        // If PickupDirectory is configured and no live remote SMTP host is set, write to disk
        if (!string.IsNullOrWhiteSpace(_options.PickupDirectory) && string.IsNullOrWhiteSpace(_options.SmtpHost))
        {
            var pickupDir = Path.IsPathRooted(_options.PickupDirectory)
                ? _options.PickupDirectory
                : Path.Combine(AppContext.BaseDirectory, _options.PickupDirectory);

            Directory.CreateDirectory(pickupDir);

            using var pickupClient = new SmtpClient
            {
                DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
                PickupDirectoryLocation = pickupDir
            };

            _logger.LogInformation("Saving email to pickup directory {PickupDir} for {Recipient}...", pickupDir, recipient);
            await pickupClient.SendMailAsync(message, cancellationToken);
            _logger.LogInformation("Email successfully saved to pickup directory for {Recipient}.", recipient);
            return;
        }

        using var client = new SmtpClient(_options.SmtpHost, _options.SmtpPort)
        {
            EnableSsl = _options.EnableSsl,
            Timeout = AppConfig.Email.SmtpTimeoutMs
        };

        if (!string.IsNullOrWhiteSpace(_options.Username) && !string.IsNullOrWhiteSpace(_options.Password))
        {
            client.Credentials = new NetworkCredential(_options.Username, _options.Password);
        }

        _logger.LogInformation("Attempting SMTP transmission to {Recipient} via {Host}:{Port}...", 
            recipient, _options.SmtpHost, _options.SmtpPort);

        await client.SendMailAsync(message, cancellationToken);

        _logger.LogInformation("SMTP message successfully delivered to {Recipient}.", recipient);
    }
}
