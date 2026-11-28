namespace Invox.Application.Common.Interfaces;

/// <summary>
/// Service responsible for generating unique, client-untrusted reference codes for submitted customer inquiries.
/// </summary>
public interface IReferenceNumberGenerator
{
    Task<string> GenerateReferenceNumberAsync(CancellationToken cancellationToken = default);
}
