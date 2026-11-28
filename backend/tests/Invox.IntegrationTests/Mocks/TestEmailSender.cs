using Invox.Application.Common.Interfaces;

namespace Invox.IntegrationTests.Mocks;

public class TestEmailSender : IEmailSender
{
    public bool IsConfigured { get; set; } = true;
    public bool ShouldFail { get; set; } = false;
    public string FailureMessage { get; set; } = "Simulated SMTP network error";
    public List<(string Recipient, string Subject, string HtmlBody, string PlainTextBody)> SentEmails { get; } = new();

    public Task SendEmailAsync(
        string recipient,
        string subject,
        string htmlBody,
        string plainTextBody,
        CancellationToken cancellationToken = default)
    {
        if (ShouldFail)
        {
            throw new InvalidOperationException(FailureMessage);
        }

        SentEmails.Add((recipient, subject, htmlBody, plainTextBody));
        return Task.CompletedTask;
    }
}
