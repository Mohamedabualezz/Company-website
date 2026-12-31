using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.ProjectRequests.Dtos;

/// <summary>
/// Data transfer object received from the interactive 6-step Project Builder.
/// </summary>
public class CreateProjectRequestDto : IValidatableObject
{
    [Required(ErrorMessage = "Project type is required.")]
    public string ProjectType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Project scope is required.")]
    [StringLength(128, MinimumLength = 2, ErrorMessage = "Project scope must be between 2 and 128 characters.")]
    public string ProjectScope { get; set; } = string.Empty;

    [Required(ErrorMessage = "Complexity is required.")]
    public string Complexity { get; set; } = string.Empty;

    [Required(ErrorMessage = "Project description is required.")]
    [StringLength(4000, MinimumLength = 15, ErrorMessage = "Project description must be between 15 and 4000 characters.")]
    public string ProjectDescription { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selected features list cannot be null.")]
    public List<string> SelectedFeatures { get; set; } = new();

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 150 characters.")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "Company name cannot exceed 150 characters.")]
    public string? CompanyName { get; set; }

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
    [StringLength(256, ErrorMessage = "Email address cannot exceed 256 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^[+0-9\s\-()]{7,32}$", ErrorMessage = "Please provide a valid phone number (7-20 digits and standard separators).")]
    [StringLength(32, ErrorMessage = "Phone number cannot exceed 32 characters.")]
    public string Phone { get; set; } = string.Empty;

    public static readonly string[] AllowedProjectTypes =
    [
        "corporate-website",
        "landing-page",
        "ecommerce-store",
        "mobile-app",
        "saas-platform",
        "erp-system",
        "custom-software",
        "other"
    ];

    private static readonly Dictionary<string, string> DisplayToCanonicalMapping = new(StringComparer.OrdinalIgnoreCase)
    {
        // Canonical slugs
        { "corporate-website", "corporate-website" },
        { "landing-page", "landing-page" },
        { "ecommerce-store", "ecommerce-store" },
        { "mobile-app", "mobile-app" },
        { "saas-platform", "saas-platform" },
        { "erp-system", "erp-system" },
        { "custom-software", "custom-software" },
        { "other", "other" },

        // English Titles & Aliases
        { "web-development", "corporate-website" },
        { "web development", "corporate-website" },
        { "web", "corporate-website" },
        { "corporate website", "corporate-website" },
        { "corporate", "corporate-website" },
        { "landing page", "landing-page" },
        { "landing page & ui/ux", "landing-page" },
        { "landing page and ui/ux", "landing-page" },
        { "landing", "landing-page" },
        { "ui/ux design", "landing-page" },
        { "ui-ux-design", "landing-page" },
        { "uiux-design", "landing-page" },
        { "ui/ux", "landing-page" },
        { "uiux", "landing-page" },
        { "ui-ux", "landing-page" },
        { "ecommerce store", "ecommerce-store" },
        { "e-commerce store", "ecommerce-store" },
        { "e-commerce platform", "ecommerce-store" },
        { "ecommerce platform", "ecommerce-store" },
        { "ecommerce", "ecommerce-store" },
        { "e-commerce", "ecommerce-store" },
        { "mobile app", "mobile-app" },
        { "mobile application", "mobile-app" },
        { "mobile application development", "mobile-app" },
        { "mobile-development", "mobile-app" },
        { "mobile development", "mobile-app" },
        { "mobile", "mobile-app" },
        { "saas development", "saas-platform" },
        { "saas-development", "saas-platform" },
        { "saas platform", "saas-platform" },
        { "saas", "saas-platform" },
        { "erp system", "erp-system" },
        { "erp / business system", "erp-system" },
        { "erp & business systems", "erp-system" },
        { "erp and business systems", "erp-system" },
        { "erp-systems", "erp-system" },
        { "erp systems", "erp-system" },
        { "erp", "erp-system" },
        { "custom software", "custom-software" },
        { "ai solutions & custom software", "custom-software" },
        { "ai solutions and custom software", "custom-software" },
        { "ai solutions", "custom-software" },
        { "ai-solutions", "custom-software" },
        { "custom", "custom-software" },
        { "something-else", "other" },
        { "something else", "other" },
        { "something", "other" },

        // Arabic Titles & Aliases
        { "تطوير تطبيقات الويب", "corporate-website" },
        { "تطوير الويب", "corporate-website" },
        { "تصميم وتطوير المواقع", "corporate-website" },
        { "موقع مؤسسي وهوية رقمية", "corporate-website" },
        { "موقع مؤسسي", "corporate-website" },
        { "تصميم واجهات وتجربة المستخدم", "landing-page" },
        { "تصميم واجهات المستخدم", "landing-page" },
        { "صفحات هبوط وتصميم واجهات", "landing-page" },
        { "صفحات هبوط", "landing-page" },
        { "منصة تجارة إلكترونية متكاملة", "ecommerce-store" },
        { "تجارة إلكترونية", "ecommerce-store" },
        { "متجر إلكتروني", "ecommerce-store" },
        { "تطبيق هواتف ذكية (iOS و Android)", "mobile-app" },
        { "تطبيق هواتف ذكية", "mobile-app" },
        { "تطبيق جوال", "mobile-app" },
        { "منصة سحابية كخدمة (SaaS)", "saas-platform" },
        { "منصة سحابية", "saas-platform" },
        { "أنظمة إدارة الأعمال المركزية (ERP)", "erp-system" },
        { "أنظمة إدارة الأعمال المركزية", "erp-system" },
        { "إدارة الأعمال المركزية", "erp-system" },
        { "حلول ذكاء اصطناعي وبرمجيات مخصصة", "custom-software" },
        { "حلول ذكاء اصطناعي", "custom-software" },
        { "برمجيات مخصصة", "custom-software" },
        { "خدمة أخرى", "other" },
        { "خدمة اخرى", "other" },
        { "شيء آخر", "other" },
        { "شيء اخر", "other" },
        { "أخرى", "other" },
        { "اخرى", "other" }
    };

    public static string NormalizeProjectType(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var trimmed = input.Trim();
        if (DisplayToCanonicalMapping.TryGetValue(trimmed, out var canonical))
        {
            return canonical;
        }

        // Normalize spaces/underscores/slashes to hyphens and lowercase
        var lower = trimmed.ToLowerInvariant()
            .Replace('_', '-')
            .Replace('/', '-')
            .Replace('&', '-');

        if (DisplayToCanonicalMapping.TryGetValue(lower, out var mappedFromLower))
        {
            return mappedFromLower;
        }

        // Keyword-based heuristics for English & Arabic input
        if (System.Text.RegularExpressions.Regex.IsMatch(lower, @"\bsaas\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || lower.Contains("سحابية"))
            return "saas-platform";
        if (System.Text.RegularExpressions.Regex.IsMatch(lower, @"\bmobile\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || lower.Contains("جوال") || lower.Contains("هواتف"))
            return "mobile-app";
        if (System.Text.RegularExpressions.Regex.IsMatch(lower, @"\b(corporate|web|website)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || lower.Contains("مؤسسي") || lower.Contains("ويب") || lower.Contains("مواقع"))
            return "corporate-website";
        if (System.Text.RegularExpressions.Regex.IsMatch(lower, @"\b(landing|ui|ux)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || lower.Contains("هبوط") || lower.Contains("واجهات"))
            return "landing-page";
        if (System.Text.RegularExpressions.Regex.IsMatch(lower, @"\b(ecommerce|e-commerce|shop|store)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || lower.Contains("تجارة") || lower.Contains("متجر"))
            return "ecommerce-store";
        if (System.Text.RegularExpressions.Regex.IsMatch(lower, @"\berp\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || lower.Contains("إدارة أعمال") || lower.Contains("مؤسسات"))
            return "erp-system";
        if (System.Text.RegularExpressions.Regex.IsMatch(lower, @"\b(custom|ai)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || lower.Contains("ذكاء") || lower.Contains("مخصصة"))
            return "custom-software";
        if (System.Text.RegularExpressions.Regex.IsMatch(lower, @"\b(other|something)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase) || lower.Contains("أخرى") || lower.Contains("اخرى") || lower.Contains("آخر") || lower.Contains("اخر"))
            return "other";

        return lower.Trim('-');
    }

    public static readonly string[] AllowedComplexities =
    [
        "Basic",
        "Intermediate",
        "Advanced"
    ];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var normalizedType = NormalizeProjectType(ProjectType);
        if (string.IsNullOrWhiteSpace(normalizedType) || !AllowedProjectTypes.Contains(normalizedType))
        {
            yield return new ValidationResult(
                $"Invalid project type '{ProjectType}'. Supported types are: {string.Join(", ", AllowedProjectTypes)}.",
                new[] { nameof(ProjectType) });
        }
        else
        {
            // Canonicalize the project type so downstream persistence receives the standard slug
            ProjectType = normalizedType;
        }

        var normalizedComplexity = Complexity?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedComplexity) || !AllowedComplexities.Any(c => string.Equals(c, normalizedComplexity, StringComparison.OrdinalIgnoreCase)))
        {
            yield return new ValidationResult(
                $"Invalid complexity '{Complexity}'. Supported options are: {string.Join(", ", AllowedComplexities)}.",
                new[] { nameof(Complexity) });
        }
    }
}
