using Invox.Domain.Common;

namespace Invox.Domain.Entities;

/// <summary>
/// Represents a company founder displayed on the public "Founders" page.
/// Managed from the founder admin dashboard.
/// </summary>
public class FounderProfile : BaseEntity, IAggregateRoot
{
    public string NameAr { get; private set; } = string.Empty;
    public string NameEn { get; private set; } = string.Empty;
    public string RoleAr { get; private set; } = string.Empty;
    public string RoleEn { get; private set; } = string.Empty;
    public string? BioAr { get; private set; }
    public string? BioEn { get; private set; }
    public string? EducationAr { get; private set; }
    public string? EducationEn { get; private set; }
    public string? PhotoUrl { get; private set; }
    public string? PortfolioUrl { get; private set; }
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public string? WhatsAppUrl { get; private set; }
    public string? LinkedInUrl { get; private set; }
    public string? GitHubUrl { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsPublished { get; private set; } = true;

    // Required for EF Core
    private FounderProfile() { }

    public FounderProfile(
        string nameAr,
        string nameEn,
        string roleAr,
        string roleEn,
        string? bioAr = null,
        string? bioEn = null,
        string? educationAr = null,
        string? educationEn = null,
        string? photoUrl = null,
        string? portfolioUrl = null,
        string? phone = null,
        string? email = null,
        string? whatsAppUrl = null,
        string? linkedInUrl = null,
        string? gitHubUrl = null,
        int displayOrder = 0,
        bool isPublished = true)
    {
        ApplyValues(
            nameAr, nameEn, roleAr, roleEn,
            bioAr, bioEn, educationAr, educationEn,
            photoUrl, portfolioUrl, phone, email,
            whatsAppUrl, linkedInUrl, gitHubUrl,
            displayOrder, isPublished);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string nameAr,
        string nameEn,
        string roleAr,
        string roleEn,
        string? bioAr,
        string? bioEn,
        string? educationAr,
        string? educationEn,
        string? photoUrl,
        string? portfolioUrl,
        string? phone,
        string? email,
        string? whatsAppUrl,
        string? linkedInUrl,
        string? gitHubUrl,
        int displayOrder,
        bool isPublished)
    {
        ApplyValues(
            nameAr, nameEn, roleAr, roleEn,
            bioAr, bioEn, educationAr, educationEn,
            photoUrl, portfolioUrl, phone, email,
            whatsAppUrl, linkedInUrl, gitHubUrl,
            displayOrder, isPublished);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void ApplyValues(
        string nameAr,
        string nameEn,
        string roleAr,
        string roleEn,
        string? bioAr,
        string? bioEn,
        string? educationAr,
        string? educationEn,
        string? photoUrl,
        string? portfolioUrl,
        string? phone,
        string? email,
        string? whatsAppUrl,
        string? linkedInUrl,
        string? gitHubUrl,
        int displayOrder,
        bool isPublished)
    {
        NameAr = nameAr.Trim();
        NameEn = nameEn.Trim();
        RoleAr = roleAr.Trim();
        RoleEn = roleEn.Trim();
        BioAr = CleanOptional(bioAr);
        BioEn = CleanOptional(bioEn);
        EducationAr = CleanOptional(educationAr);
        EducationEn = CleanOptional(educationEn);
        PhotoUrl = CleanOptional(photoUrl);
        PortfolioUrl = CleanOptional(portfolioUrl);
        Phone = CleanOptional(phone);
        Email = CleanOptional(email);
        WhatsAppUrl = CleanOptional(whatsAppUrl);
        LinkedInUrl = CleanOptional(linkedInUrl);
        GitHubUrl = CleanOptional(gitHubUrl);
        DisplayOrder = displayOrder;
        IsPublished = isPublished;
    }

    private static string? CleanOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
