using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.ProjectRequests.Dtos;
using Invox.Application.Features.Admin.ProjectRequests.Services;
using Invox.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Services;

public class AdminProjectRequestService : IAdminProjectRequestService
{
    private readonly IApplicationDbContext _context;
    private readonly IWebPushService _webPushService;
    private readonly ILogger<AdminProjectRequestService> _logger;

    public AdminProjectRequestService(
        IApplicationDbContext context,
        IWebPushService webPushService,
        ILogger<AdminProjectRequestService> logger)
    {
        _context = context;
        _webPushService = webPushService;
        _logger = logger;
    }

    public async Task<PagedResult<AdminProjectRequestDto>> GetProjectRequestsAsync(
        ProjectRequestFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var query = _context.ProjectRequests.AsNoTracking();

        // 1. Status Filter
        if (!string.IsNullOrWhiteSpace(filter.Status) && !string.Equals(filter.Status.Trim(), "All", StringComparison.OrdinalIgnoreCase))
        {
            if (Enum.TryParse<ProjectRequestStatus>(filter.Status.Trim(), ignoreCase: true, out var parsedStatus) &&
                Enum.IsDefined(typeof(ProjectRequestStatus), parsedStatus))
            {
                query = query.Where(r => r.Status == parsedStatus);
            }
            else
            {
                // Invalid status filter requested -> return empty result
                return new PagedResult<AdminProjectRequestDto>([], 0, filter.Page, filter.PageSize);
            }
        }

        // 2. Search Filter (ReferenceNumber, FullName, Email, CompanyName)
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(r =>
                r.ReferenceNumber.ToLower().Contains(search) ||
                r.FullName.ToLower().Contains(search) ||
                r.Email.ToLower().Contains(search) ||
                (r.CompanyName != null && r.CompanyName.ToLower().Contains(search)));
        }

        // 3. Total Count (database-side)
        var totalCount = await query.CountAsync(cancellationToken);

        // 4. Sorting (default: newest first)
        query = string.Equals(filter.SortOrder, "asc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderBy(r => r.CreatedAtUtc).ThenBy(r => r.Id)
            : query.OrderByDescending(r => r.CreatedAtUtc).ThenByDescending(r => r.Id);

        // 5. Pagination
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(r => new AdminProjectRequestDto
            {
                Id = r.Id,
                ReferenceNumber = r.ReferenceNumber,
                ProjectType = r.ProjectType,
                ProjectScope = r.ProjectScope,
                Complexity = r.Complexity.ToString(),
                ProjectDescription = r.ProjectDescription,
                SelectedFeatures = r.SelectedFeatures,
                FullName = r.FullName,
                CompanyName = r.CompanyName,
                Email = r.Email,
                Phone = r.Phone,
                Status = r.Status.ToString(),
                ClientId = r.ClientId,
                IsReturningClient = r.IsReturningClient,
                CreatedAtUtc = r.CreatedAtUtc,
                UpdatedAtUtc = r.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminProjectRequestDto>(items, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<AdminProjectRequestDto?> GetProjectRequestByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await _context.ProjectRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (entity == null)
        {
            return null;
        }

        return MapToDto(entity);
    }

    public async Task<AdminProjectRequestDto?> GetProjectRequestByReferenceNumberAsync(
        string referenceNumber,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(referenceNumber))
        {
            return null;
        }

        var normalizedRef = referenceNumber.Trim().ToUpperInvariant();
        var entity = await _context.ProjectRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.ReferenceNumber.ToUpper() == normalizedRef, cancellationToken);

        if (entity == null)
        {
            return null;
        }

        return MapToDto(entity);
    }

    public async Task<AdminProjectRequestDto?> UpdateStatusAsync(
        Guid id,
        string newStatus,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(newStatus))
        {
            throw new ArgumentException("Status must be provided.", nameof(newStatus));
        }

        if (!Enum.TryParse<ProjectRequestStatus>(newStatus.Trim(), ignoreCase: true, out var parsedStatus) ||
            !Enum.IsDefined(typeof(ProjectRequestStatus), parsedStatus))
        {
            throw new ArgumentException(
                $"Invalid project request status '{newStatus}'. Allowed values: New, InReview, Contacted, InProgress, Completed, Archived.",
                nameof(newStatus));
        }

        var entity = await _context.ProjectRequests
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (entity == null)
        {
            return null;
        }

        var previousStatus = entity.Status;
        entity.UpdateStatus(parsedStatus);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("ProjectRequest {Id} ({ReferenceNumber}) status updated to {Status}.",
            entity.Id, entity.ReferenceNumber, entity.Status);

        if (entity.ClientId.HasValue && previousStatus != parsedStatus)
        {
            try
            {
                var statusLabel = parsedStatus switch
                {
                    ProjectRequestStatus.New => "Received",
                    ProjectRequestStatus.InReview => "In Review",
                    ProjectRequestStatus.Contacted => "Contacted",
                    ProjectRequestStatus.InProgress => "In Progress",
                    ProjectRequestStatus.Completed => "Completed",
                    ProjectRequestStatus.Archived => "Archived",
                    _ => parsedStatus.ToString()
                };

                await _webPushService.SendToClientAsync(entity.ClientId.Value, new WebPushPayload
                {
                    Title = $"Project Update: {entity.ReferenceNumber}",
                    Body = $"Your project request status is now: {statusLabel}.",
                    Url = "/portal?tab=projects",
                    Tag = $"project-status-{entity.ReferenceNumber}",
                    Type = "project-status",
                    EntityId = entity.ReferenceNumber,
                    CreatedAtUtc = DateTime.UtcNow
                }, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to send Web Push notification to Client {ClientId} for project status update {ReferenceNumber}.",
                    entity.ClientId.Value, entity.ReferenceNumber);
            }
        }

        return MapToDto(entity);
    }

    private static AdminProjectRequestDto MapToDto(Invox.Domain.Entities.ProjectRequest entity)
    {
        return new AdminProjectRequestDto
        {
            Id = entity.Id,
            ReferenceNumber = entity.ReferenceNumber,
            ProjectType = entity.ProjectType,
            ProjectScope = entity.ProjectScope,
            Complexity = entity.Complexity.ToString(),
            ProjectDescription = entity.ProjectDescription,
            SelectedFeatures = entity.SelectedFeatures,
            FullName = entity.FullName,
            CompanyName = entity.CompanyName,
            Email = entity.Email,
            Phone = entity.Phone,
            Status = entity.Status.ToString(),
            ClientId = entity.ClientId,
            IsReturningClient = entity.IsReturningClient,
            CreatedAtUtc = entity.CreatedAtUtc,
            UpdatedAtUtc = entity.UpdatedAtUtc
        };
    }
}
