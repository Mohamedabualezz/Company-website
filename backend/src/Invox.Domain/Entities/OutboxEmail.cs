using Invox.Domain.Common;
using Invox.Domain.Enums;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents an email queued for reliable background transmission or retry.
/// </summary>
public class OutboxEmail : BaseEntity, IAggregateRoot
{
    public string Recipient { get; private set; } = string.Empty;
    public string Subject { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public OutboxEmailStatus Status { get; private set; } = OutboxEmailStatus.Pending;
    public int RetryCount { get; private set; }
    public DateTime? NextRetryAtUtc { get; private set; }
    public DateTime? SentAtUtc { get; private set; }
    public string? ErrorMessage { get; private set; }

    // Required for EF Core
    private OutboxEmail() { }

    public OutboxEmail(
        string recipient,
        string subject,
        string body)
    {
        Recipient = recipient;
        Subject = subject;
        Body = body;
        Status = OutboxEmailStatus.Pending;
        RetryCount = 0;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsProcessing()
    {
        Status = OutboxEmailStatus.Processing;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsSent(DateTime sentAtUtc)
    {
        Status = OutboxEmailStatus.Sent;
        SentAtUtc = sentAtUtc;
        NextRetryAtUtc = null;
        ErrorMessage = null;
        UpdatedAtUtc = sentAtUtc;
    }

    public void ScheduleRetry(string errorMessage, DateTime nextRetryAtUtc)
    {
        RetryCount++;
        ErrorMessage = errorMessage;
        NextRetryAtUtc = nextRetryAtUtc;
        Status = OutboxEmailStatus.Pending;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsPermanentlyFailed(string errorMessage)
    {
        RetryCount++;
        ErrorMessage = errorMessage;
        NextRetryAtUtc = null;
        Status = OutboxEmailStatus.Failed;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ResetFromStaleProcessing()
    {
        Status = OutboxEmailStatus.Pending;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ResetForManualRetry()
    {
        Status = OutboxEmailStatus.Pending;
        RetryCount = 0;
        NextRetryAtUtc = null;
        ErrorMessage = null;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    // Deprecated backward-compatible method
    public void MarkAsFailed(string errorMessage, DateTime? nextRetryAtUtc)
    {
        if (nextRetryAtUtc.HasValue)
        {
            ScheduleRetry(errorMessage, nextRetryAtUtc.Value);
        }
        else
        {
            MarkAsPermanentlyFailed(errorMessage);
        }
    }
}
