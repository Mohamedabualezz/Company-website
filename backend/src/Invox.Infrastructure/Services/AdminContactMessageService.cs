using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Application.Features.Admin.ContactMessages.Dtos;
using Invox.Application.Features.Admin.ContactMessages.Services;
using Invox.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Invox.Infrastructure.Services;

public class AdminContactMessageService : IAdminContactMessageService
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<AdminContactMessageService> _logger;

    public AdminContactMessageService(
        IApplicationDbContext context,
        ILogger<AdminContactMessageService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<AdminContactMessageDto>> GetContactMessagesAsync(
        ContactMessageFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        var query = _context.ContactMessages.AsNoTracking();

        // 1. Status Filter
        if (!string.IsNullOrWhiteSpace(filter.Status) && !string.Equals(filter.Status.Trim(), "All", StringComparison.OrdinalIgnoreCase))
        {
            if (Enum.TryParse<ContactMessageStatus>(filter.Status.Trim(), ignoreCase: true, out var parsedStatus) &&
                Enum.IsDefined(typeof(ContactMessageStatus), parsedStatus))
            {
                query = query.Where(m => m.Status == parsedStatus);
            }
            else
            {
                return new PagedResult<AdminContactMessageDto>([], 0, filter.Page, filter.PageSize);
            }
        }

        // 2. Search Filter (FullName, Email, Subject, Phone, Message)
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(m =>
                m.FullName.ToLower().Contains(search) ||
                m.Email.ToLower().Contains(search) ||
                m.Subject.ToLower().Contains(search) ||
                (m.Phone != null && m.Phone.ToLower().Contains(search)) ||
                m.Message.ToLower().Contains(search));
        }

        // 3. Total Count (database-side)
        var totalCount = await query.CountAsync(cancellationToken);

        // 4. Sorting (default: newest first)
        query = string.Equals(filter.SortOrder, "asc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderBy(m => m.CreatedAtUtc).ThenBy(m => m.Id)
            : query.OrderByDescending(m => m.CreatedAtUtc).ThenByDescending(m => m.Id);

        // 5. Pagination
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(m => new AdminContactMessageDto
            {
                Id = m.Id,
                FullName = m.FullName,
                Email = m.Email,
                Phone = m.Phone,
                Subject = m.Subject,
                Message = m.Message,
                Status = m.Status.ToString(),
                CreatedAtUtc = m.CreatedAtUtc,
                UpdatedAtUtc = m.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminContactMessageDto>(items, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<AdminContactMessageDto?> GetContactMessageByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await _context.ContactMessages
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (entity == null)
        {
            return null;
        }

        return MapToDto(entity);
    }

    public async Task<AdminContactMessageDto?> UpdateStatusAsync(
        Guid id,
        string newStatus,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(newStatus))
        {
            throw new ArgumentException("Status must be provided.", nameof(newStatus));
        }

        if (!Enum.TryParse<ContactMessageStatus>(newStatus.Trim(), ignoreCase: true, out var parsedStatus) ||
            !Enum.IsDefined(typeof(ContactMessageStatus), parsedStatus))
        {
            throw new ArgumentException(
                $"Invalid contact message status '{newStatus}'. Allowed values: Unread, Read, Replied, Archived.",
                nameof(newStatus));
        }

        var entity = await _context.ContactMessages
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (entity == null)
        {
            return null;
        }

        entity.UpdateStatus(parsedStatus);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("ContactMessage {Id} status updated to {Status}.", entity.Id, entity.Status);

        return MapToDto(entity);
    }

    private static AdminContactMessageDto MapToDto(Invox.Domain.Entities.ContactMessage entity)
    {
        return new AdminContactMessageDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            Email = entity.Email,
            Phone = entity.Phone,
            Subject = entity.Subject,
            Message = entity.Message,
            Status = entity.Status.ToString(),
            CreatedAtUtc = entity.CreatedAtUtc,
            UpdatedAtUtc = entity.UpdatedAtUtc
        };
    }
}
