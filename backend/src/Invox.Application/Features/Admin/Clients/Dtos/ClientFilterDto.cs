namespace Invox.Application.Features.Admin.Clients.Dtos;

public class ClientFilterDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }
    public string? ClientType { get; set; } // "All", "New", "Returning"
    public string? SortOrder { get; set; } = "desc";
}
