using System.ComponentModel.DataAnnotations;

namespace Invox.Application.Features.Admin.Portfolio.Dtos;

public class CreatePortfolioProjectDto
{
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Slug is required.")]
    [StringLength(200, ErrorMessage = "Slug cannot exceed 200 characters.")]
    [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", ErrorMessage = "Slug must contain only lowercase alphanumeric characters separated by single hyphens (e.g. 'smart-logistics-platform').")]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Short description is required.")]
    [StringLength(500, ErrorMessage = "Short description cannot exceed 500 characters.")]
    public string ShortDescription { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(4000, ErrorMessage = "Description cannot exceed 4000 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "At least one technology is required.")]
    [MinLength(1, ErrorMessage = "At least one technology must be specified.")]
    public List<string> Technologies { get; set; } = [];

    [Required(ErrorMessage = "Thumbnail URL is required.")]
    [StringLength(500, ErrorMessage = "Thumbnail URL cannot exceed 500 characters.")]
    public string ThumbnailUrl { get; set; } = string.Empty;

    [Url(ErrorMessage = "Please enter a valid URL (e.g. https://example.com).")]
    [StringLength(500, ErrorMessage = "Project URL cannot exceed 500 characters.")]
    public string? ProjectUrl { get; set; }

    public bool IsFeatured { get; set; } = false;

    public int DisplayOrder { get; set; } = 0;

    public bool IsPublished { get; set; } = true;
}
