using System.Net;
using System.Text;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Domain.Entities;
using Microsoft.Extensions.Options;

namespace Invox.Infrastructure.Services;

public class EmailTemplateService : IEmailTemplateService
{
    private readonly string _adminBaseUrl;

    public EmailTemplateService(IOptions<EmailOptions>? emailOptions = null)
    {
        var configured = emailOptions?.Value.AdminDashboardBaseUrl;
        _adminBaseUrl = string.IsNullOrWhiteSpace(configured)
            ? "http://localhost:4200"
            : configured.Trim().TrimEnd('/');
    }
    public (string HtmlBody, string PlainTextBody) RenderProjectRequestEmail(ProjectRequest request)
    {
        var refNum = WebUtility.HtmlEncode(request.ReferenceNumber);
        var fullName = WebUtility.HtmlEncode(request.FullName);
        var companyName = string.IsNullOrWhiteSpace(request.CompanyName)
            ? "<em>Not specified</em>"
            : WebUtility.HtmlEncode(request.CompanyName);
        var email = WebUtility.HtmlEncode(request.Email);
        var phone = WebUtility.HtmlEncode(request.Phone);
        var projectType = WebUtility.HtmlEncode(request.ProjectType);
        var projectScope = WebUtility.HtmlEncode(request.ProjectScope);
        var complexity = WebUtility.HtmlEncode(request.Complexity.ToString());
        var description = WebUtility.HtmlEncode(request.ProjectDescription);
        var isReturning = request.IsReturningClient;
        var clientStatusLabel = isReturning ? "Returning Client" : "New Client";
        var clientBadgeBg = isReturning ? "#4f46e5" : "#059669";
        var submissionTime = request.CreatedAtUtc.ToString("yyyy-MM-dd HH:mm:ss") + " UTC";

        var featuresHtml = new StringBuilder();
        if (request.SelectedFeatures.Count > 0)
        {
            featuresHtml.Append("<ul style=\"margin: 0; padding-left: 20px; color: #cbd5e1;\">");
            foreach (var feature in request.SelectedFeatures)
            {
                featuresHtml.Append($"<li style=\"margin-bottom: 4px;\">{WebUtility.HtmlEncode(feature)}</li>");
            }
            featuresHtml.Append("</ul>");
        }
        else
        {
            featuresHtml.Append("<span style=\"color: #94a3b8;\">None selected</span>");
        }

        var html = $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <title>New Project Builder Inquiry - {refNum}</title>
</head>
<body style=""margin: 0; padding: 0; background-color: #0b0f19; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; color: #f8fafc;"">
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #0b0f19; padding: 32px 16px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""100%"" style=""max-width: 600px; background-color: #111827; border: 1px solid #1f2937; border-radius: 12px; overflow: hidden; box-shadow: 0 10px 25px -5px rgba(0,0,0,0.5);"">
          <!-- Header -->
          <tr>
            <td style=""background: linear-gradient(135deg, #1e3a8a 0%, #3b82f6 100%); padding: 28px 32px; text-align: left;"">
              <table role=""presentation"" width=""100%"">
                <tr>
                  <td>
                    <span style=""font-size: 22px; font-weight: 800; letter-spacing: 1.5px; color: #ffffff;"">INVOX</span>
                    <span style=""font-size: 13px; font-weight: 500; color: #bfdbfe; margin-left: 8px; text-transform: uppercase; letter-spacing: 1px;"">Platform Notification</span>
                  </td>
                  <td align=""right"">
                    <span style=""display: inline-block; padding: 4px 10px; background-color: rgba(255,255,255,0.15); border-radius: 9999px; font-size: 12px; font-weight: 600; color: #ffffff; margin-right: 6px;"">
                      {complexity}
                    </span>
                    <span style=""display: inline-block; padding: 4px 10px; background-color: {clientBadgeBg}; border-radius: 9999px; font-size: 12px; font-weight: 600; color: #ffffff;"">
                      {clientStatusLabel}
                    </span>
                  </td>
                </tr>
              </table>
              <h1 style=""margin: 16px 0 0 0; font-size: 20px; font-weight: 700; color: #ffffff;"">New Project Inquiry Received</h1>
              <p style=""margin: 4px 0 0 0; font-size: 14px; color: #dbeafe;"">Reference: <strong style=""font-family: monospace;"">{refNum}</strong></p>
            </td>
          </tr>

          <!-- Content Body -->
          <tr>
            <td style=""padding: 32px;"">
              <h2 style=""margin: 0 0 16px 0; font-size: 15px; text-transform: uppercase; letter-spacing: 0.05em; color: #60a5fa; border-bottom: 1px solid #1f2937; padding-bottom: 8px;"">Client Contact Details</h2>
              <table role=""presentation"" width=""100%"" style=""margin-bottom: 24px; font-size: 14px;"">
                <tr>
                  <td width=""130"" style=""color: #94a3b8; padding: 6px 0;"">Client Status:</td>
                  <td style=""color: #f8fafc; font-weight: 700; padding: 6px 0;"">
                    <span style=""display: inline-block; padding: 2px 8px; background-color: {clientBadgeBg}; border-radius: 4px; font-size: 12px;"">{clientStatusLabel}</span>
                  </td>
                </tr>
                <tr>
                  <td width=""130"" style=""color: #94a3b8; padding: 6px 0;"">Full Name:</td>
                  <td style=""color: #f8fafc; font-weight: 600; padding: 6px 0;"">{fullName}</td>
                </tr>
                <tr>
                  <td style=""color: #94a3b8; padding: 6px 0;"">Company:</td>
                  <td style=""color: #f8fafc; padding: 6px 0;"">{companyName}</td>
                </tr>
                <tr>
                  <td style=""color: #94a3b8; padding: 6px 0;"">Email:</td>
                  <td style=""color: #38bdf8; padding: 6px 0;""><a href=""mailto:{email}"" style=""color: #38bdf8; text-decoration: none;"">{email}</a></td>
                </tr>
                <tr>
                  <td style=""color: #94a3b8; padding: 6px 0;"">Phone:</td>
                  <td style=""color: #f8fafc; padding: 6px 0;"">{phone}</td>
                </tr>
                <tr>
                  <td style=""color: #94a3b8; padding: 6px 0;"">Submitted At:</td>
                  <td style=""color: #f8fafc; padding: 6px 0;"">{submissionTime}</td>
                </tr>
              </table>

              <h2 style=""margin: 0 0 16px 0; font-size: 15px; text-transform: uppercase; letter-spacing: 0.05em; color: #60a5fa; border-bottom: 1px solid #1f2937; padding-bottom: 8px;"">Project Specification</h2>
              <table role=""presentation"" width=""100%"" style=""margin-bottom: 24px; font-size: 14px;"">
                <tr>
                  <td width=""130"" style=""color: #94a3b8; padding: 6px 0;"">Project Type:</td>
                  <td style=""color: #f8fafc; font-weight: 600; padding: 6px 0;"">{projectType}</td>
                </tr>
                <tr>
                  <td style=""color: #94a3b8; padding: 6px 0;"">Scope:</td>
                  <td style=""color: #f8fafc; padding: 6px 0;"">{projectScope}</td>
                </tr>
                <tr>
                  <td style=""color: #94a3b8; padding: 6px 0;"">Complexity:</td>
                  <td style=""color: #f8fafc; padding: 6px 0;"">{complexity}</td>
                </tr>
              </table>

              <h2 style=""margin: 0 0 12px 0; font-size: 15px; text-transform: uppercase; letter-spacing: 0.05em; color: #60a5fa; border-bottom: 1px solid #1f2937; padding-bottom: 8px;"">Selected Features</h2>
              <div style=""background-color: #1e293b; border-radius: 8px; padding: 16px; margin-bottom: 24px;"">
                {featuresHtml}
              </div>

              <h2 style=""margin: 0 0 12px 0; font-size: 15px; text-transform: uppercase; letter-spacing: 0.05em; color: #60a5fa; border-bottom: 1px solid #1f2937; padding-bottom: 8px;"">Project Description</h2>
              <div style=""background-color: #1e293b; border-radius: 8px; padding: 16px; color: #e2e8f0; font-size: 14px; line-height: 1.6; white-space: pre-wrap; margin-bottom: 24px;"">
{description}
              </div>

              <!-- Direct Action Link to Specific Request -->
              <div style=""text-align: center; padding: 16px 0;"">
                <a href=""{WebUtility.HtmlEncode(_adminBaseUrl)}/admin/project-requests?referenceNumber={refNum}"" style=""display: inline-block; background: linear-gradient(135deg, #2563eb 0%, #1d4ed8 100%); color: #ffffff; text-decoration: none; padding: 12px 28px; border-radius: 8px; font-weight: 700; font-size: 14px; letter-spacing: 0.5px; box-shadow: 0 4px 12px rgba(37,99,235,0.3);"">
                  Open Specific Request in Admin Dashboard &rarr;
                </a>
              </div>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color: #0f172a; padding: 20px 32px; text-align: center; border-top: 1px solid #1f2937; font-size: 12px; color: #64748b;"">
              <p style=""margin: 0;"">This is an automated operational inquiry dispatched from the INVOX Software Company platform.</p>
              <p style=""margin: 6px 0 0 0;"">All inquiries are dispatched exclusively to the authorized INVOX official mailbox.</p>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";

        var plainText = $@"
============================================================
INVOX PLATFORM NOTIFICATION - NEW PROJECT INQUIRY
============================================================
Reference: {request.ReferenceNumber}
Complexity: {request.Complexity}
Client Status: {clientStatusLabel}
Submitted: {submissionTime}

CLIENT CONTACT DETAILS
------------------------------------------------------------
Full Name: {request.FullName}
Company:   {(string.IsNullOrWhiteSpace(request.CompanyName) ? "Not specified" : request.CompanyName)}
Email:     {request.Email}
Phone:     {request.Phone}

PROJECT SPECIFICATION
------------------------------------------------------------
Project Type: {request.ProjectType}
Scope:        {request.ProjectScope}
Complexity:   {request.Complexity}

SELECTED FEATURES
------------------------------------------------------------
{(request.SelectedFeatures.Count > 0 ? string.Join("\n", request.SelectedFeatures.Select(f => "* " + f)) : "None selected")}

PROJECT DESCRIPTION
------------------------------------------------------------
{request.ProjectDescription}

DIRECT ACTION LINK
------------------------------------------------------------
Open Request Details: {_adminBaseUrl}/admin/project-requests?referenceNumber={request.ReferenceNumber}

============================================================
INVOX Software Company - Automated Customer Inquiry System
============================================================
";

        return (html, plainText);
    }

    public (string HtmlBody, string PlainTextBody) RenderContactMessageEmail(ContactMessage message)
    {
        var fullName = WebUtility.HtmlEncode(message.FullName);
        var email = WebUtility.HtmlEncode(message.Email);
        var phone = string.IsNullOrWhiteSpace(message.Phone)
            ? "<em>Not provided</em>"
            : WebUtility.HtmlEncode(message.Phone);
        var subject = WebUtility.HtmlEncode(message.Subject);
        var msgText = WebUtility.HtmlEncode(message.Message);

        var html = $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <title>New Contact Message - {subject}</title>
</head>
<body style=""margin: 0; padding: 0; background-color: #0b0f19; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; color: #f8fafc;"">
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #0b0f19; padding: 32px 16px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""100%"" style=""max-width: 600px; background-color: #111827; border: 1px solid #1f2937; border-radius: 12px; overflow: hidden; box-shadow: 0 10px 25px -5px rgba(0,0,0,0.5);"">
          <!-- Header -->
          <tr>
            <td style=""background: linear-gradient(135deg, #0f766e 0%, #14b8a6 100%); padding: 28px 32px; text-align: left;"">
              <span style=""font-size: 22px; font-weight: 800; letter-spacing: 1.5px; color: #ffffff;"">INVOX</span>
              <span style=""font-size: 13px; font-weight: 500; color: #ccfbf1; margin-left: 8px; text-transform: uppercase; letter-spacing: 1px;"">Direct Message</span>
              <h1 style=""margin: 16px 0 0 0; font-size: 20px; font-weight: 700; color: #ffffff;"">New Contact Form Message</h1>
            </td>
          </tr>

          <!-- Content Body -->
          <tr>
            <td style=""padding: 32px;"">
              <h2 style=""margin: 0 0 16px 0; font-size: 15px; text-transform: uppercase; letter-spacing: 0.05em; color: #2dd4bf; border-bottom: 1px solid #1f2937; padding-bottom: 8px;"">Sender Information</h2>
              <table role=""presentation"" width=""100%"" style=""margin-bottom: 24px; font-size: 14px;"">
                <tr>
                  <td width=""130"" style=""color: #94a3b8; padding: 6px 0;"">Sender Name:</td>
                  <td style=""color: #f8fafc; font-weight: 600; padding: 6px 0;"">{fullName}</td>
                </tr>
                <tr>
                  <td style=""color: #94a3b8; padding: 6px 0;"">Email:</td>
                  <td style=""color: #38bdf8; padding: 6px 0;""><a href=""mailto:{email}"" style=""color: #38bdf8; text-decoration: none;"">{email}</a></td>
                </tr>
                <tr>
                  <td style=""color: #94a3b8; padding: 6px 0;"">Phone:</td>
                  <td style=""color: #f8fafc; padding: 6px 0;"">{phone}</td>
                </tr>
                <tr>
                  <td style=""color: #94a3b8; padding: 6px 0;"">Subject:</td>
                  <td style=""color: #f8fafc; font-weight: 600; padding: 6px 0;"">{subject}</td>
                </tr>
              </table>

              <h2 style=""margin: 0 0 12px 0; font-size: 15px; text-transform: uppercase; letter-spacing: 0.05em; color: #2dd4bf; border-bottom: 1px solid #1f2937; padding-bottom: 8px;"">Message Content</h2>
              <div style=""background-color: #1e293b; border-radius: 8px; padding: 20px; color: #e2e8f0; font-size: 14px; line-height: 1.6; white-space: pre-wrap;"">
{msgText}
              </div>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color: #0f172a; padding: 20px 32px; text-align: center; border-top: 1px solid #1f2937; font-size: 12px; color: #64748b;"">
              <p style=""margin: 0;"">This is an automated operational inquiry dispatched from the INVOX Software Company platform.</p>
              <p style=""margin: 6px 0 0 0;"">All inquiries are dispatched exclusively to the authorized INVOX official mailbox.</p>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";

        var plainText = $@"
============================================================
INVOX PLATFORM NOTIFICATION - NEW CONTACT MESSAGE
============================================================
Received: {message.CreatedAtUtc:yyyy-MM-dd HH:mm:ss} UTC

SENDER INFORMATION
------------------------------------------------------------
Sender Name: {message.FullName}
Email:       {message.Email}
Phone:       {(string.IsNullOrWhiteSpace(message.Phone) ? "Not provided" : message.Phone)}
Subject:     {message.Subject}

MESSAGE CONTENT
------------------------------------------------------------
{message.Message}

============================================================
INVOX Software Company - Automated Customer Inquiry System
============================================================
";

        return (html, plainText);
    }
}
