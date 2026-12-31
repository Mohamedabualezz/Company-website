using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.ProjectRequests.Dtos;
using Invox.Application.Features.ProjectRequests.Services;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Invox.Infrastructure.Services;

public class ProjectRequestService : IProjectRequestService
{
    private readonly IApplicationDbContext _context;
    private readonly IReferenceNumberGenerator _referenceNumberGenerator;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly INotificationDispatcher _notificationDispatcher;
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<ProjectRequestService> _logger;

    public ProjectRequestService(
        IApplicationDbContext context,
        IReferenceNumberGenerator referenceNumberGenerator,
        IEmailTemplateService emailTemplateService,
        INotificationDispatcher notificationDispatcher,
        IOptions<EmailOptions> emailOptions,
        ILogger<ProjectRequestService> logger)
    {
        _context = context;
        _referenceNumberGenerator = referenceNumberGenerator;
        _emailTemplateService = emailTemplateService;
        _notificationDispatcher = notificationDispatcher;
        _emailOptions = emailOptions.Value;
        _logger = logger;
    }

    public async Task<ProjectRequestResponseDto> CreateProjectRequestAsync(
        CreateProjectRequestDto dto,
        CancellationToken cancellationToken = default)
    {
        // Parse complexity enum safely
        if (!Enum.TryParse<ProjectComplexity>(dto.Complexity.Trim(), ignoreCase: true, out var complexity))
        {
            complexity = ProjectComplexity.Intermediate;
        }

        // Normalize input fields
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var rawPhone = dto.Phone.Trim();
        var canonicalPhone = NormalizePhoneDigits(rawPhone);
        var fullName = dto.FullName.Trim();
        var companyName = string.IsNullOrWhiteSpace(dto.CompanyName) ? null : dto.CompanyName.Trim();

        // 1. Client Identification & Request Linking:
        // Match strictly by normalized email so every email owns its own Client profile
        // and requests submitted with one email are never hijacked onto a different email's account
        // just because a phone number happened to be reused.
        var client = await _context.Clients
            .Include(c => c.ProjectRequests)
            .FirstOrDefaultAsync(c => c.Email == normalizedEmail, cancellationToken);

        bool isReturningClient;

        if (client != null)
        {
            // Existing client: check whether they have actual previous requests
            isReturningClient = client.ProjectRequests.Any();

            // Update contact details with any newly provided information
            client.UpdateDetails(fullName, rawPhone, companyName);
        }
        else
        {
            // Auto-create new Client record
            isReturningClient = false;
            client = new Client(fullName, normalizedEmail, rawPhone, companyName);
            _context.Clients.Add(client);
        }

        // 2. Generate guaranteed unique server-side reference number
        var referenceNumber = await _referenceNumberGenerator.GenerateReferenceNumberAsync(cancellationToken);

        // 3. Instantiate independent domain entity linked to the client
        var projectRequest = new ProjectRequest(
            referenceNumber: referenceNumber,
            projectType: dto.ProjectType.Trim().ToLowerInvariant(),
            projectScope: dto.ProjectScope.Trim(),
            complexity: complexity,
            projectDescription: dto.ProjectDescription.Trim(),
            selectedFeatures: dto.SelectedFeatures,
            fullName: fullName,
            email: normalizedEmail,
            phone: rawPhone,
            companyName: companyName,
            clientId: client.Id,
            isReturningClient: isReturningClient);

        // 4. Create persistent notification for founders clearly indicating New vs Returning client
        var clientStatusLabel = isReturningClient ? "Returning Client" : "New Client";
        var notificationTitle = $"New Project Request: {referenceNumber} [{clientStatusLabel}]";
        var notificationMessage = $"Customer '{projectRequest.FullName}' [{clientStatusLabel}] submitted an inquiry for {projectRequest.ProjectType} ({complexity}) on {projectRequest.CreatedAtUtc:yyyy-MM-dd HH:mm} UTC. Scope: {projectRequest.ProjectScope}.";

        var notification = new Notification(
            title: notificationTitle,
            message: notificationMessage,
            notificationType: NotificationType.ProjectRequestReceived,
            relatedEntityId: referenceNumber);

        // 5. Render branded HTML email template for official company inbox
        var (htmlBody, _) = _emailTemplateService.RenderProjectRequestEmail(projectRequest);

        // 6. Create OutboxEmail addressed strictly to the official company email
        var outboxEmail = new OutboxEmail(
            recipient: _emailOptions.CompanyEmail,
            subject: $"[INVOX Inquiry] New Project Request: {referenceNumber} - {projectRequest.FullName} [{clientStatusLabel}]",
            body: htmlBody);

        // 7. Commit client, customer submission, persistent notification, and outbox email in one transaction
        _context.ProjectRequests.Add(projectRequest);
        _context.Notifications.Add(notification);
        _context.OutboxEmails.Add(outboxEmail);

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Successfully created ProjectRequest {ReferenceNumber} (Client: {ClientId}, {StatusLabel}), Notification {NotifId}, and OutboxEmail {EmailId} for {Recipient}.",
            referenceNumber, client.Id, clientStatusLabel, notification.Id, outboxEmail.Id, _emailOptions.CompanyEmail);

        // 8. Broadcast real-time SignalR event to connected founders (non-blocking, failure-tolerant)
        await _notificationDispatcher.BroadcastProjectRequestNotificationAsync(notification, cancellationToken);

        return new ProjectRequestResponseDto
        {
            ReferenceNumber = projectRequest.ReferenceNumber,
            Status = projectRequest.Status.ToString(),
            SubmittedAtUtc = projectRequest.CreatedAtUtc,
            Message = "Your project request has been submitted successfully."
        };
    }

    public static string NormalizePhoneDigits(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return string.Empty;
        }

        var digits = new string(phone.Where(char.IsDigit).ToArray());

        // Strip international 00 prefix (e.g. 002010... -> 2010...)
        if (digits.StartsWith("00", StringComparison.Ordinal) && digits.Length > 9)
        {
            digits = digits[2..];
        }

        // Canonicalize local Egyptian mobile numbers (01XXXXXXXXX -> 201XXXXXXXXX)
        if (digits.Length == 11 && digits.StartsWith("01", StringComparison.Ordinal))
        {
            digits = "20" + digits[1..];
        }

        return digits;
    }

    /// <summary>
    /// Ensures any project requests whose Email matches the client's normalized email
    /// are linked to that client's ID (repairs orphaned requests or legacy phone-match mislinks).
    /// </summary>
    public static async Task<int> RepairEmailLinkedRequestsAsync(
        IApplicationDbContext context,
        Guid clientId,
        string? email,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = string.IsNullOrWhiteSpace(email) ? string.Empty : email.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(normalizedEmail))
        {
            return 0;
        }

        var mislinkedRequests = await context.ProjectRequests
            .Include(r => r.Client)
            .Where(r => r.Email.ToLower() == normalizedEmail
                && r.ClientId != clientId
                && (r.ClientId == null || (r.Client != null && r.Client.Email.ToLower() != normalizedEmail)))
            .ToListAsync(cancellationToken);

        if (mislinkedRequests.Count == 0)
        {
            return 0;
        }

        var hasExistingRequests = await context.ProjectRequests
            .AnyAsync(r => r.ClientId == clientId, cancellationToken);

        foreach (var req in mislinkedRequests.OrderBy(r => r.CreatedAtUtc))
        {
            req.LinkToClient(clientId, hasExistingRequests);
            hasExistingRequests = true;
        }

        await context.SaveChangesAsync(cancellationToken);
        return mislinkedRequests.Count;
    }
}
