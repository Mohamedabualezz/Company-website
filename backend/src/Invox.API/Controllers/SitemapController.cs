using System.Text;
using System.Xml;
using Invox.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Invox.API.Controllers;

/// <summary>
/// Serves a dynamic XML sitemap for public pages and published portfolio projects.
/// </summary>
[ApiController]
[Route("api/sitemap.xml")]
public class SitemapController : ControllerBase
{
    private readonly IApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public SitemapController(IApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpGet]
    [ResponseCache(Duration = 3600)]
    public async Task<IActionResult> GetSitemap(CancellationToken cancellationToken)
    {
        var baseUrl = (_configuration["APP_URL"] ?? "http://localhost:4200").Trim().TrimEnd('/');

        var staticPaths = new[]
        {
            "/",
            "/services",
            "/projects",
            "/about",
            "/contact",
            "/project-builder"
        };

        var projects = await _context.PortfolioProjects
            .AsNoTracking()
            .Where(p => p.IsPublished)
            .OrderBy(p => p.DisplayOrder)
            .Select(p => new { p.Slug, LastMod = p.UpdatedAtUtc ?? p.CreatedAtUtc })
            .ToListAsync(cancellationToken);

        var sb = new StringBuilder();
        var settings = new XmlWriterSettings
        {
            Encoding = Encoding.UTF8,
            Indent = true
        };

        using (var writer = XmlWriter.Create(sb, settings))
        {
            writer.WriteStartDocument();
            writer.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");

            foreach (var path in staticPaths)
            {
                writer.WriteStartElement("url");
                writer.WriteElementString("loc", $"{baseUrl}{path}");
                writer.WriteElementString("changefreq", path == "/" ? "weekly" : "monthly");
                writer.WriteEndElement();
            }

            foreach (var proj in projects)
            {
                writer.WriteStartElement("url");
                writer.WriteElementString("loc", $"{baseUrl}/projects/{Uri.EscapeDataString(proj.Slug)}");
                writer.WriteElementString("lastmod", proj.LastMod.ToString("yyyy-MM-dd"));
                writer.WriteElementString("changefreq", "monthly");
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndDocument();
        }

        return Content(sb.ToString(), "application/xml", Encoding.UTF8);
    }
}
