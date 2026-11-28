using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Contact.Dtos;
using Invox.Application.Features.Contact.Services;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Invox.Infrastructure.Services;

public class ContactMessageService : IContactMessageService
{
    private readonly IApplicationDbContext _context;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly INotificationDispatcher _notificationDispatcher;
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<ContactMessageService> _logger;

    public ContactMessageService(
        IApplicationDbContext context,
        IEmailTemplateService emailTemplateService,
        INotificationDispatcher notificationDispatcher,
        IOptions<EmailOptions> emailOptions,
        ILogger<ContactMessageService> logger)
    {
        _context = context;
        _emailTemplateService = emailTemplateService;
        _notificationDispatcher = notificationDispatcher;
        _emailOptions = emailOptions.Value;
        _logger = logger;
    }

    public async Task<ContactMessageResponseDto> CreateContactMessageAsync(
        CreateContactMessageDto dto,
        CancellationToken cancellationToken = default)
    {
        // Normalize optional phone (empty or whitespace string becomes null)
        var phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();

        var contactMessage = new ContactMessage(
            fullName: dto.FullName.Trim(),
            email: dto.Email.Trim().ToLowerInvariant(),
            subject: dto.Subject.Trim(),
            message: dto.Message.Trim(),
            phone: phone);

        // 1. Create persistent notification for founders
        var notification = new Notification(
            title: $"New Contact Message: {contactMessage.Subject}",
            message: $"Message from '{contactMessage.FullName}' ({contactMessage.Email}): {contactMessage.Subject}",
            notificationType: NotificationType.ContactMessageReceived,
            relatedEntityId: contactMessage.Id.ToString());

        // 2. Render branded HTML email template for official company inbox
        var (htmlBody, _) = _emailTemplateService.RenderContactMessageEmail(contactMessage);

        // 3. Create OutboxEmail addressed strictly to the official company email
        var outboxEmail = new OutboxEmail(
            recipient: _emailOptions.CompanyEmail,
            subject: $"[INVOX Contact] {contactMessage.Subject} - {contactMessage.FullName}",
            body: htmlBody);

        // 4. Atomically commit contact message, persistent notification, and outbox email in one transaction
        _context.ContactMessages.Add(contactMessage);
        _context.Notifications.Add(notification);
        _context.OutboxEmails.Add(outboxEmail);

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully created ContactMessage {Id}, associated Notification {NotifId}, and queued OutboxEmail {EmailId} for {Recipient}.",
            contactMessage.Id, notification.Id, outboxEmail.Id, _emailOptions.CompanyEmail);

        // 5. Broadcast real-time SignalR event to connected founders (non-blocking, failure-tolerant)
        await _notificationDispatcher.BroadcastContactMessageNotificationAsync(notification, cancellationToken);

        return new ContactMessageResponseDto
        {
            Id = contactMessage.Id,
            Status = contactMessage.Status.ToString(),
            CreatedAtUtc = contactMessage.CreatedAtUtc,
            Message = "Your message has been sent successfully. We will get back to you shortly."
        };
    }
}
