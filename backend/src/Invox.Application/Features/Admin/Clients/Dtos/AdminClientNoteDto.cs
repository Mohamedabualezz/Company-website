namespace Invox.Application.Features.Admin.Clients.Dtos;

public class AdminClientNoteDto
{
    public Guid Id { get; init; }
    public Guid ClientId { get; init; }
    public string Content { get; init; } = string.Empty;
    public string? AuthorEmail { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
