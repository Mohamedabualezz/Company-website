using System.Security.Cryptography;
using Invox.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Invox.Infrastructure.Services;

public class ReferenceNumberGenerator : IReferenceNumberGenerator
{
    private const string CharacterSet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ"; // Unambiguous characters
    private readonly IApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ReferenceNumberGenerator(IApplicationDbContext context, IDateTimeProvider dateTimeProvider)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<string> GenerateReferenceNumberAsync(CancellationToken cancellationToken = default)
    {
        var datePrefix = _dateTimeProvider.UtcNow.ToString("yyyyMMdd");

        for (int attempt = 0; attempt < 20; attempt++)
        {
            var randomChars = new char[6];
            for (int i = 0; i < randomChars.Length; i++)
            {
                var index = RandomNumberGenerator.GetInt32(0, CharacterSet.Length);
                randomChars[i] = CharacterSet[index];
            }

            var referenceNumber = $"INV-REQ-{datePrefix}-{new string(randomChars)}";

            var exists = await _context.ProjectRequests
                .AnyAsync(r => r.ReferenceNumber == referenceNumber, cancellationToken);

            if (!exists)
            {
                return referenceNumber;
            }
        }

        throw new InvalidOperationException("Unable to generate a unique reference number after multiple attempts.");
    }
}
