namespace Invox.Domain.Entities;

/// <summary>
/// Immutable security audit trail recording sensitive administrative actions.
/// </summary>
public class AuditLog
{
    public Guid Id { get; private set; }
    public string ActorUserId { get; private set; } = string.Empty;
    public string ActorEmail { get; private set; } = string.Empty;
    public string Action { get; private set; } = string.Empty;
    public string EntityType { get; private set; } = string.Empty;
    public string? EntityId { get; private set; }
    public string? Summary { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private AuditLog() { }

    public AuditLog(
        string actorUserId,
        string actorEmail,
        string action,
        string entityType,
        string? entityId = null,
        string? summary = null)
    {
        Id = Guid.NewGuid();
        ActorUserId = actorUserId.Length > 100 ? actorUserId[..100] : actorUserId;
        ActorEmail = actorEmail.Length > 256 ? actorEmail[..256] : actorEmail;
        Action = action.Length > 80 ? action[..80] : action;
        EntityType = entityType.Length > 80 ? entityType[..80] : entityType;
        EntityId = entityId != null && entityId.Length > 100 ? entityId[..100] : entityId;
        Summary = summary != null && summary.Length > 1000 ? summary[..1000] : summary;
        CreatedAtUtc = DateTime.UtcNow;
    }
}
