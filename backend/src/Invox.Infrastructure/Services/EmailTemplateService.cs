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
    private readonly string _supportEmail;

    public EmailTemplateService(IOptions<EmailOptions>? emailOptions = null)
    {
        var configured = emailOptions?.Value.AdminDashboardBaseUrl;
        _adminBaseUrl = string.IsNullOrWhiteSpace(configured)
            ? "http://localhost:4200"
            : configured.Trim().TrimEnd('/');

        var configuredSupport = emailOptions?.Value.CompanyEmail;
        if (string.IsNullOrWhiteSpace(configuredSupport))
        {
            configuredSupport = emailOptions?.Value.FromAddress;
        }
        _supportEmail = (configuredSupport ?? string.Empty).Trim();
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
            featuresHtml.Append("<ul style=\"margin: 0; padding-left: 20px; color: #1e293b; font-size: 14px; line-height: 1.7;\">");
            foreach (var feature in request.SelectedFeatures)
            {
                featuresHtml.Append($"<li style=\"margin-bottom: 4px;\">{WebUtility.HtmlEncode(feature)}</li>");
            }
            featuresHtml.Append("</ul>");
        }
        else
        {
            featuresHtml.Append("<span style=\"color: #64748b; font-size: 13px;\">None selected</span>");
        }

        var clientPillBg = isReturning ? "#e0e7ff" : "#dcfce7";
        var clientPillFg = isReturning ? "#3730a3" : "#166534";

        var html = $@"<!DOCTYPE html>
<html lang=""en"" dir=""ltr"">
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <meta name=""color-scheme"" content=""light"">
  <meta name=""supported-color-schemes"" content=""light"">
  <title>New Project Inquiry - {refNum}</title>
</head>
<body style=""margin: 0; padding: 0; background-color: #f1f5f9; font-family: 'Segoe UI', Tahoma, Arial, sans-serif; color: #0f172a; direction: ltr;"">
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #f1f5f9; padding: 28px 14px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""max-width: 580px; background-color: #ffffff; border: 1px solid #e2e8f0; border-radius: 16px; overflow: hidden;"">
          <!-- Clean Brand Header -->
          <tr>
            <td style=""background-color: #0f2342; padding: 26px 28px; text-align: left; border-bottom: 4px solid #2563eb;"">
              <div style=""font-size: 24px; font-weight: 800; letter-spacing: 2px; color: #ffffff; line-height: 1;"">INVOX</div>
              <div style=""margin-top: 12px;"">
                <span style=""display: inline-block; padding: 4px 10px; border-radius: 999px; background-color: #1e3a63; color: #bfdbfe; font-size: 11px; font-weight: 700; letter-spacing: 0.6px; margin-right: 6px; margin-bottom: 6px;"">NEW PROJECT INQUIRY</span>
                <span style=""display: inline-block; padding: 4px 10px; border-radius: 999px; background-color: {clientBadgeBg}; color: #ffffff; font-size: 11px; font-weight: 700; margin-right: 6px; margin-bottom: 6px;"">{clientStatusLabel}</span>
                <span style=""display: inline-block; padding: 4px 10px; border-radius: 999px; background-color: rgba(255,255,255,0.16); color: #f1f5f9; font-size: 11px; font-weight: 600; margin-bottom: 6px;"">{complexity}</span>
              </div>
              <h1 style=""margin: 12px 0 8px 0; font-size: 21px; line-height: 1.35; font-weight: 700; color: #ffffff;"">New Project Request Received</h1>
              <div style=""display: inline-block; padding: 5px 12px; border-radius: 8px; background-color: rgba(255,255,255,0.12); color: #e2e8f0; font-size: 12px; font-family: 'Courier New', Courier, monospace; letter-spacing: 0.4px; white-space: nowrap;"">{refNum}</div>
            </td>
          </tr>

          <!-- Content Body -->
          <tr>
            <td style=""padding: 28px;"">
              <h2 style=""margin: 0 0 12px 0; font-size: 12px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.8px; color: #1e3a63;"">Client Contact Details</h2>
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 24px 0; background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px; font-size: 14px;"">
                <tr>
                  <td width=""120"" style=""padding: 11px 16px; color: #64748b; border-bottom: 1px solid #e2e8f0;"">Client Status</td>
                  <td style=""padding: 11px 16px; border-bottom: 1px solid #e2e8f0;"">
                    <span style=""display: inline-block; padding: 3px 10px; border-radius: 999px; background-color: {clientPillBg}; color: {clientPillFg}; font-size: 12px; font-weight: 700;"">{clientStatusLabel}</span>
                  </td>
                </tr>
                <tr>
                  <td style=""padding: 11px 16px; color: #64748b; border-bottom: 1px solid #e2e8f0;"">Full Name</td>
                  <td style=""padding: 11px 16px; color: #0f172a; font-weight: 700; border-bottom: 1px solid #e2e8f0;"">{fullName}</td>
                </tr>
                <tr>
                  <td style=""padding: 11px 16px; color: #64748b; border-bottom: 1px solid #e2e8f0;"">Company</td>
                  <td style=""padding: 11px 16px; color: #0f172a; border-bottom: 1px solid #e2e8f0;"">{companyName}</td>
                </tr>
                <tr>
                  <td style=""padding: 11px 16px; color: #64748b; border-bottom: 1px solid #e2e8f0;"">Email</td>
                  <td style=""padding: 11px 16px; border-bottom: 1px solid #e2e8f0;""><a href=""mailto:{email}"" style=""color: #2563eb; text-decoration: none; font-weight: 600;"">{email}</a></td>
                </tr>
                <tr>
                  <td style=""padding: 11px 16px; color: #64748b; border-bottom: 1px solid #e2e8f0;"">Phone</td>
                  <td style=""padding: 11px 16px; color: #0f172a; border-bottom: 1px solid #e2e8f0;"">{phone}</td>
                </tr>
                <tr>
                  <td style=""padding: 11px 16px; color: #64748b;"">Submitted At</td>
                  <td style=""padding: 11px 16px; color: #334155; font-size: 13px;"">{submissionTime}</td>
                </tr>
              </table>

              <h2 style=""margin: 0 0 12px 0; font-size: 12px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.8px; color: #1e3a63;"">Project Specification</h2>
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 24px 0; background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px; font-size: 14px;"">
                <tr>
                  <td width=""120"" style=""padding: 11px 16px; color: #64748b; border-bottom: 1px solid #e2e8f0;"">Project Type</td>
                  <td style=""padding: 11px 16px; color: #0f172a; font-weight: 700; border-bottom: 1px solid #e2e8f0;"">{projectType}</td>
                </tr>
                <tr>
                  <td style=""padding: 11px 16px; color: #64748b; border-bottom: 1px solid #e2e8f0;"">Scope</td>
                  <td style=""padding: 11px 16px; color: #0f172a; border-bottom: 1px solid #e2e8f0;"">{projectScope}</td>
                </tr>
                <tr>
                  <td style=""padding: 11px 16px; color: #64748b;"">Complexity</td>
                  <td style=""padding: 11px 16px; color: #0f172a; font-weight: 600;"">{complexity}</td>
                </tr>
              </table>

              <h2 style=""margin: 0 0 12px 0; font-size: 12px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.8px; color: #1e3a63;"">Selected Features</h2>
              <div style=""background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px; padding: 14px 18px; margin-bottom: 24px;"">
                {featuresHtml}
              </div>

              <h2 style=""margin: 0 0 12px 0; font-size: 12px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.8px; color: #1e3a63;"">Project Description</h2>
              <div style=""background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px; padding: 16px 18px; color: #1e293b; font-size: 14px; line-height: 1.7; white-space: pre-wrap; margin-bottom: 26px;"">{description}</div>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
                <tr>
                  <td align=""center"">
                    <a href=""{WebUtility.HtmlEncode(_adminBaseUrl)}/admin/project-requests?referenceNumber={refNum}"" style=""display: inline-block; background-color: #2563eb; color: #ffffff; text-decoration: none; padding: 12px 28px; border-radius: 8px; font-weight: 700; font-size: 14px;"">Open Request in Admin Dashboard &rarr;</a>
                  </td>
                </tr>
              </table>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color: #f8fafc; padding: 18px 28px; text-align: center; border-top: 1px solid #e2e8f0; font-size: 12px; color: #64748b;"">
              <p style=""margin: 0;"">&copy; {DateTime.UtcNow.Year} INVOX Software Company &mdash; Automated Operational Notification</p>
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

        var html = $@"<!DOCTYPE html>
<html lang=""en"" dir=""ltr"">
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <meta name=""color-scheme"" content=""light"">
  <meta name=""supported-color-schemes"" content=""light"">
  <title>New Contact Message - {subject}</title>
</head>
<body style=""margin: 0; padding: 0; background-color: #f1f5f9; font-family: 'Segoe UI', Tahoma, Arial, sans-serif; color: #0f172a; direction: ltr;"">
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #f1f5f9; padding: 28px 14px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""max-width: 580px; background-color: #ffffff; border: 1px solid #e2e8f0; border-radius: 16px; overflow: hidden;"">
          <!-- Clean Brand Header -->
          <tr>
            <td style=""background-color: #0f2342; padding: 26px 28px; text-align: left; border-bottom: 4px solid #0d9488;"">
              <div style=""font-size: 24px; font-weight: 800; letter-spacing: 2px; color: #ffffff; line-height: 1;"">INVOX</div>
              <div style=""margin-top: 12px;"">
                <span style=""display: inline-block; padding: 4px 10px; border-radius: 999px; background-color: #134e4a; color: #99f6e4; font-size: 11px; font-weight: 700; letter-spacing: 0.6px;"">DIRECT CONTACT MESSAGE</span>
              </div>
              <h1 style=""margin: 12px 0 0 0; font-size: 21px; line-height: 1.35; font-weight: 700; color: #ffffff;"">New Contact Form Message</h1>
            </td>
          </tr>

          <!-- Content Body -->
          <tr>
            <td style=""padding: 28px;"">
              <h2 style=""margin: 0 0 12px 0; font-size: 12px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.8px; color: #0f766e;"">Sender Information</h2>
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 24px 0; background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px; font-size: 14px;"">
                <tr>
                  <td width=""120"" style=""padding: 11px 16px; color: #64748b; border-bottom: 1px solid #e2e8f0;"">Sender Name</td>
                  <td style=""padding: 11px 16px; color: #0f172a; font-weight: 700; border-bottom: 1px solid #e2e8f0;"">{fullName}</td>
                </tr>
                <tr>
                  <td style=""padding: 11px 16px; color: #64748b; border-bottom: 1px solid #e2e8f0;"">Email</td>
                  <td style=""padding: 11px 16px; border-bottom: 1px solid #e2e8f0;""><a href=""mailto:{email}"" style=""color: #0d9488; text-decoration: none; font-weight: 600;"">{email}</a></td>
                </tr>
                <tr>
                  <td style=""padding: 11px 16px; color: #64748b; border-bottom: 1px solid #e2e8f0;"">Phone</td>
                  <td style=""padding: 11px 16px; color: #0f172a; border-bottom: 1px solid #e2e8f0;"">{phone}</td>
                </tr>
                <tr>
                  <td style=""padding: 11px 16px; color: #64748b;"">Subject</td>
                  <td style=""padding: 11px 16px; color: #0f172a; font-weight: 700;"">{subject}</td>
                </tr>
              </table>

              <h2 style=""margin: 0 0 12px 0; font-size: 12px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.8px; color: #0f766e;"">Message Content</h2>
              <div style=""background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px; padding: 16px 18px; color: #1e293b; font-size: 14px; line-height: 1.7; white-space: pre-wrap; margin-bottom: 26px;"">{msgText}</div>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
                <tr>
                  <td align=""center"">
                    <a href=""{WebUtility.HtmlEncode(_adminBaseUrl)}/admin/contact-messages"" style=""display: inline-block; background-color: #0d9488; color: #ffffff; text-decoration: none; padding: 12px 28px; border-radius: 8px; font-weight: 700; font-size: 14px;"">Open Contact Messages &rarr;</a>
                  </td>
                </tr>
              </table>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color: #f8fafc; padding: 18px 28px; text-align: center; border-top: 1px solid #e2e8f0; font-size: 12px; color: #64748b;"">
              <p style=""margin: 0;"">&copy; {DateTime.UtcNow.Year} INVOX Software Company &mdash; Automated Operational Notification</p>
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

    public (string Subject, string HtmlBody, string PlainTextBody) RenderPasswordResetOtpEmail(
        string fullName,
        string otpCode,
        int expiryMinutes,
        string language,
        bool isGoogleOnlyAccount)
    {
        var isAr = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase);
        var dir = isAr ? "rtl" : "ltr";
        var align = isAr ? "right" : "left";
        var displayName = string.IsNullOrWhiteSpace(fullName)
            ? (isAr ? "عميلنا العزيز" : "Valued User")
            : fullName.Trim();
        var safeName = WebUtility.HtmlEncode(displayName);
        var safeOtp = WebUtility.HtmlEncode(otpCode);
        var resetPageUrl = WebUtility.HtmlEncode($"{_adminBaseUrl}/portal/forgot-password");
        var siteUrl = WebUtility.HtmlEncode(_adminBaseUrl);

        var subject = isAr
            ? $"رمز التحقق ({otpCode}) لاستعادة كلمة المرور – INVOX"
            : $"Your INVOX Verification Code ({otpCode}) – Password Reset";

        var preheader = isAr
            ? $"رمز التحقق الخاص بك هو {otpCode} وصالح لمدة {expiryMinutes} دقائق."
            : $"Your verification code is {otpCode} and expires in {expiryMinutes} minutes.";

        var badgeText = isAr ? "استعادة الحساب" : "ACCOUNT RECOVERY";
        var heading = isAr ? "رمز التحقق لإعادة تعيين كلمة المرور" : "Password Reset Verification Code";
        var greeting = isAr ? $"مرحباً {safeName}،" : $"Hello {safeName},";
        var intro = isAr
            ? "تلقّينا طلباً لإعادة تعيين كلمة المرور الخاصة بحسابك في منصة <strong>INVOX</strong>. أدخل رمز التحقق التالي لإكمال العملية بأمان:"
            : "We received a request to reset the password for your <strong>INVOX</strong> account. Enter the verification code below to continue securely:";

        var codeLabel = isAr ? "رمز التحقق (6 أرقام)" : "VERIFICATION CODE";
        var expiryLabel = isAr ? "صلاحية الرمز" : "Expires in";
        var expiryValue = isAr ? $"{expiryMinutes} دقائق من وقت الإرسال" : $"{expiryMinutes} minutes";
        var usageLabel = isAr ? "الاستخدام" : "Usage";
        var usageValue = isAr ? "مرة واحدة فقط" : "Single use only";
        var tipLabel = isAr ? "تأمين الحساب" : "Security tip";
        var tipValue = isAr ? "لا تشارك هذا الرمز مع أي شخص" : "Never share this code with anyone";
        var ctaText = isAr ? "العودة لصفحة إدخال الرمز" : "Return to Reset Page";

        var googleNoteHtml = isGoogleOnlyAccount
            ? (isAr
                ? @"<table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 20px 0;""><tr><td style=""padding: 14px 16px; border-radius: 8px; background-color: #eff6ff; border: 1px solid #bfdbfe; color: #1e3a8a; font-size: 13px; line-height: 1.75;""><strong>ملاحظة لحسابات Google:</strong> هذا الحساب مسجّل عبر Google ولا يحتوي على كلمة مرور محلية بعد. يمكنك الاستمرار بالدخول مباشرة بحساب Google، أو استخدام الرمز أعلاه لإنشاء كلمة مرور محلية إضافية.</td></tr></table>"
                : @"<table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 20px 0;""><tr><td style=""padding: 14px 16px; border-radius: 8px; background-color: #eff6ff; border: 1px solid #bfdbfe; color: #1e3a8a; font-size: 13px; line-height: 1.7;""><strong>Note for Google Sign-In accounts:</strong> This account uses Google Sign-In and does not have a local password yet. You can keep signing in directly with Google, or use the code above to set a local password.</td></tr></table>")
            : string.Empty;

        var safety = isAr
            ? "إذا لم تطلب إعادة تعيين كلمة المرور، يمكنك تجاهل هذه الرسالة بأمان ولن يتم تغيير أي بيانات في حسابك."
            : "If you did not request a password reset, you can safely ignore this email—your account remains unchanged.";

        var supportLineHtml = !string.IsNullOrWhiteSpace(_supportEmail)
            ? (isAr
                ? $@"<p style=""margin: 6px 0 0 0; font-size: 12px; color: #64748b;"">هل تحتاج مساعدة؟ تواصل معنا على <a href=""mailto:{WebUtility.HtmlEncode(_supportEmail)}"" style=""color: #1e3a63; text-decoration: none; font-weight: 600;"">{WebUtility.HtmlEncode(_supportEmail)}</a></p>"
                : $@"<p style=""margin: 6px 0 0 0; font-size: 12px; color: #64748b;"">Need help? Contact us at <a href=""mailto:{WebUtility.HtmlEncode(_supportEmail)}"" style=""color: #1e3a63; text-decoration: none; font-weight: 600;"">{WebUtility.HtmlEncode(_supportEmail)}</a></p>")
            : string.Empty;

        var footerBrand = isAr
            ? $@"© {DateTime.UtcNow.Year} <a href=""{siteUrl}"" style=""color: #1e3a63; text-decoration: none; font-weight: 700;"">INVOX Software Company</a> — رسالة أمنية آلية."
            : $@"© {DateTime.UtcNow.Year} <a href=""{siteUrl}"" style=""color: #1e3a63; text-decoration: none; font-weight: 700;"">INVOX Software Company</a> — Automated security message.";

        var html = $@"<!DOCTYPE html>
<html lang=""{(isAr ? "ar" : "en")}"" dir=""{dir}"">
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <meta name=""color-scheme"" content=""light"">
  <meta name=""supported-color-schemes"" content=""light"">
  <title>{WebUtility.HtmlEncode(subject)}</title>
</head>
<body style=""margin: 0; padding: 0; background-color: #f1f5f9; font-family: 'Segoe UI', Tahoma, Arial, sans-serif; color: #0f172a; direction: {dir};"">
  <div style=""display: none; max-height: 0; overflow: hidden; opacity: 0; mso-hide: all;"">{WebUtility.HtmlEncode(preheader)}</div>
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #f1f5f9; padding: 32px 16px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""max-width: 560px; background-color: #ffffff; border: 1px solid #e2e8f0; border-radius: 16px; overflow: hidden;"">
          <tr>
            <td style=""background-color: #0f2342; padding: 28px 32px; text-align: {align}; border-bottom: 4px solid #2563eb;"">
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
                <tr>
                  <td style=""text-align: {align};"">
                    <span style=""display: inline-block; font-size: 24px; font-weight: 800; letter-spacing: 2px; color: #ffffff; direction: ltr;"">INVOX</span>
                    <div style=""margin-top: 14px;"">
                      <span style=""display: inline-block; padding: 4px 10px; border-radius: 999px; background-color: #1e3a63; color: #bfdbfe; font-size: 11px; font-weight: 700; letter-spacing: 0.6px;"">{badgeText}</span>
                    </div>
                    <h1 style=""margin: 12px 0 0 0; font-size: 21px; line-height: 1.4; font-weight: 700; color: #ffffff;"">{heading}</h1>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
          <tr>
            <td style=""padding: 32px; text-align: {align};"">
              <p style=""margin: 0 0 12px 0; font-size: 16px; color: #0f172a; font-weight: 700;"">{greeting}</p>
              <p style=""margin: 0 0 24px 0; font-size: 14px; color: #334155; line-height: 1.8;"">{intro}</p>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 24px 0; background-color: #f8fafc; border: 2px dashed #2563eb; border-radius: 12px;"">
                <tr>
                  <td style=""padding: 22px 16px; text-align: center;"">
                    <div style=""font-size: 11px; font-weight: 700; letter-spacing: 0.8px; color: #475569; text-transform: uppercase; margin-bottom: 10px;"">{codeLabel}</div>
                    <div style=""font-family: 'Courier New', Courier, monospace; font-size: 36px; font-weight: 800; letter-spacing: 10px; color: #0f2342; direction: ltr; unicode-bidi: embed; padding-left: 10px;"">{safeOtp}</div>
                  </td>
                </tr>
              </table>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0; background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px;"">
                <tr>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #475569; border-bottom: 1px solid #e2e8f0;"">{expiryLabel}</td>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #0f172a; font-weight: 700; text-align: {(isAr ? "left" : "right")}; border-bottom: 1px solid #e2e8f0;"">{expiryValue}</td>
                </tr>
                <tr>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #475569; border-bottom: 1px solid #e2e8f0;"">{usageLabel}</td>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #0f172a; font-weight: 700; text-align: {(isAr ? "left" : "right")}; border-bottom: 1px solid #e2e8f0;"">{usageValue}</td>
                </tr>
                <tr>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #475569;"">{tipLabel}</td>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #b45309; font-weight: 700; text-align: {(isAr ? "left" : "right")};"">{tipValue}</td>
                </tr>
              </table>

              {googleNoteHtml}

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0;"">
                <tr>
                  <td align=""center"">
                    <a href=""{resetPageUrl}"" style=""display: inline-block; padding: 12px 28px; background-color: #2563eb; color: #ffffff; text-decoration: none; font-size: 14px; font-weight: 700; border-radius: 8px;"">{ctaText}</a>
                  </td>
                </tr>
              </table>

              <p style=""margin: 0; font-size: 13px; color: #64748b; line-height: 1.75;"">{safety}</p>
            </td>
          </tr>
          <tr>
            <td style=""background-color: #f8fafc; padding: 20px 32px; text-align: center; border-top: 1px solid #e2e8f0;"">
              <p style=""margin: 0; font-size: 12px; color: #64748b;"">{footerBrand}</p>
              {supportLineHtml}
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";

        var googleNotePlain = isGoogleOnlyAccount
            ? (isAr
                ? "\nملاحظة: حسابك مسجّل عبر Google ولا يحتوي على كلمة مرور محلية بعد. يمكنك الدخول بـ Google مباشرة أو استخدام هذا الرمز لإنشاء كلمة مرور محلية.\n"
                : "\nNote: This account uses Google Sign-In and does not have a local password yet. You can continue signing in with Google directly, or use this code to create a local password.\n")
            : string.Empty;

        var plainText = isAr
            ? $"مرحباً {displayName}،\n\nتلقّينا طلباً لإعادة تعيين كلمة المرور لحسابك في INVOX.\nرمز التحقق الخاص بك هو: {otpCode}\n\n- الصلاحية: {expiryMinutes} دقائق\n- الاستخدام: مرة واحدة فقط\n- لا تشارك هذا الرمز مع أي شخص\n{googleNotePlain}\nالعودة لصفحة الاستعادة: {_adminBaseUrl}/portal/forgot-password\n\n{safety}\n\nINVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nالدعم: {_supportEmail}" : string.Empty)
            : $"Hello {displayName},\n\nWe received a request to reset the password for your INVOX account.\nYour verification code is: {otpCode}\n\n- Expires in: {expiryMinutes} minutes\n- Usage: Single use only\n- Never share this code with anyone\n{googleNotePlain}\nReturn to reset page: {_adminBaseUrl}/portal/forgot-password\n\n{safety}\n\nINVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nSupport: {_supportEmail}" : string.Empty);

        return (subject, html, plainText);
    }

    public (string Subject, string HtmlBody, string PlainTextBody) RenderPasswordChangedAlertEmail(
        string fullName,
        DateTime changedAtUtc,
        string language)
    {
        var isAr = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase);
        var dir = isAr ? "rtl" : "ltr";
        var align = isAr ? "right" : "left";
        var displayName = string.IsNullOrWhiteSpace(fullName)
            ? (isAr ? "عميلنا العزيز" : "Valued User")
            : fullName.Trim();
        var safeName = WebUtility.HtmlEncode(displayName);
        var timestamp = changedAtUtc.ToString("yyyy-MM-dd HH:mm") + " UTC";
        var loginUrl = WebUtility.HtmlEncode($"{_adminBaseUrl}/portal/login");
        var siteUrl = WebUtility.HtmlEncode(_adminBaseUrl);

        var subject = isAr
            ? "تنبيه أمني: تم تغيير كلمة المرور لحسابك – INVOX"
            : "Security Alert: Your INVOX Password Was Changed";

        var badgeText = isAr ? "تنبيه أمني" : "SECURITY ALERT";
        var heading = isAr ? "تم تحديث كلمة المرور بنجاح" : "Your Account Password Was Changed";
        var greeting = isAr ? $"مرحباً {safeName}،" : $"Hello {safeName},";
        var body = isAr
            ? "نؤكد لك أنه تم تحديث كلمة المرور الخاصة بحسابك في منصة <strong>INVOX</strong> بنجاح، وتم تسجيل الخروج من جميع الجلسات القديمة تلقائياً لحماية حسابك."
            : "This confirms that the password for your <strong>INVOX</strong> account was updated successfully. All previous active sessions have been signed out automatically for your security.";
        var timeLabel = isAr ? "وقت التغيير" : "Changed at";
        var sessionsLabel = isAr ? "الجلسات السابقة" : "Previous sessions";
        var sessionsValue = isAr ? "تم إلغاؤها بالكامل" : "Signed out & revoked";
        var warningTitle = isAr ? "لم تقم بهذا التغيير؟" : "Didn't make this change?";
        var warning = isAr
            ? "إذا لم تكن أنت من غيّر كلمة المرور، يرجى تغييرها فوراً والتواصل مع فريق الدعم وتأمين بريدك الإلكتروني."
            : "If you did not make this change, please reset your password immediately, secure your email account, and contact our support team.";
        var ctaText = isAr ? "تسجيل الدخول لحسابك" : "Sign In to Your Account";

        var supportLineHtml = !string.IsNullOrWhiteSpace(_supportEmail)
            ? (isAr
                ? $@"<p style=""margin: 6px 0 0 0; font-size: 12px; color: #64748b;"">للدعم الفوري: <a href=""mailto:{WebUtility.HtmlEncode(_supportEmail)}"" style=""color: #0f766e; text-decoration: none; font-weight: 600;"">{WebUtility.HtmlEncode(_supportEmail)}</a></p>"
                : $@"<p style=""margin: 6px 0 0 0; font-size: 12px; color: #64748b;"">Immediate support: <a href=""mailto:{WebUtility.HtmlEncode(_supportEmail)}"" style=""color: #0f766e; text-decoration: none; font-weight: 600;"">{WebUtility.HtmlEncode(_supportEmail)}</a></p>")
            : string.Empty;

        var footerBrand = isAr
            ? $@"© {DateTime.UtcNow.Year} <a href=""{siteUrl}"" style=""color: #0f766e; text-decoration: none; font-weight: 700;"">INVOX Software Company</a> — رسالة أمنية آلية."
            : $@"© {DateTime.UtcNow.Year} <a href=""{siteUrl}"" style=""color: #0f766e; text-decoration: none; font-weight: 700;"">INVOX Software Company</a> — Automated security message.";

        var html = $@"<!DOCTYPE html>
<html lang=""{(isAr ? "ar" : "en")}"" dir=""{dir}"">
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <meta name=""color-scheme"" content=""light"">
  <meta name=""supported-color-schemes"" content=""light"">
  <title>{WebUtility.HtmlEncode(subject)}</title>
</head>
<body style=""margin: 0; padding: 0; background-color: #f1f5f9; font-family: 'Segoe UI', Tahoma, Arial, sans-serif; color: #0f172a; direction: {dir};"">
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #f1f5f9; padding: 32px 16px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""max-width: 560px; background-color: #ffffff; border: 1px solid #e2e8f0; border-radius: 16px; overflow: hidden;"">
          <tr>
            <td style=""background-color: #0f2342; padding: 28px 32px; text-align: {align}; border-bottom: 4px solid #0d9488;"">
              <span style=""display: inline-block; font-size: 24px; font-weight: 800; letter-spacing: 2px; color: #ffffff; direction: ltr;"">INVOX</span>
              <div style=""margin-top: 14px;"">
                <span style=""display: inline-block; padding: 4px 10px; border-radius: 999px; background-color: #134e4a; color: #99f6e4; font-size: 11px; font-weight: 700; letter-spacing: 0.6px;"">{badgeText}</span>
              </div>
              <h1 style=""margin: 12px 0 0 0; font-size: 21px; line-height: 1.4; font-weight: 700; color: #ffffff;"">{heading}</h1>
            </td>
          </tr>
          <tr>
            <td style=""padding: 32px; text-align: {align};"">
              <p style=""margin: 0 0 12px 0; font-size: 16px; color: #0f172a; font-weight: 700;"">{greeting}</p>
              <p style=""margin: 0 0 22px 0; font-size: 14px; color: #334155; line-height: 1.8;"">{body}</p>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0; background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px;"">
                <tr>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #475569; border-bottom: 1px solid #e2e8f0;"">{timeLabel}</td>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #0f172a; font-weight: 700; text-align: {(isAr ? "left" : "right")}; border-bottom: 1px solid #e2e8f0; direction: ltr;"">{timestamp}</td>
                </tr>
                <tr>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #475569;"">{sessionsLabel}</td>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #0f766e; font-weight: 700; text-align: {(isAr ? "left" : "right")};"">{sessionsValue}</td>
                </tr>
              </table>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0;"">
                <tr>
                  <td style=""padding: 14px 16px; border-radius: 8px; background-color: #fef2f2; border: 1px solid #fecaca; color: #991b1b; font-size: 13px; line-height: 1.75;"">
                    <strong>{warningTitle}</strong><br />{warning}
                  </td>
                </tr>
              </table>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
                <tr>
                  <td align=""center"">
                    <a href=""{loginUrl}"" style=""display: inline-block; padding: 12px 28px; background-color: #0d9488; color: #ffffff; text-decoration: none; font-size: 14px; font-weight: 700; border-radius: 8px;"">{ctaText}</a>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
          <tr>
            <td style=""background-color: #f8fafc; padding: 20px 32px; text-align: center; border-top: 1px solid #e2e8f0;"">
              <p style=""margin: 0; font-size: 12px; color: #64748b;"">{footerBrand}</p>
              {supportLineHtml}
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";

        var plainText = isAr
            ? $"مرحباً {displayName}،\n\nتم تحديث كلمة المرور الخاصة بحسابك في INVOX بتاريخ {timestamp}.\nتم إلغاء جميع الجلسات السابقة لحماية حسابك.\n\n{warningTitle} {warning}\nتسجيل الدخول: {_adminBaseUrl}/portal/login\n\nINVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nالدعم: {_supportEmail}" : string.Empty)
            : $"Hello {displayName},\n\nYour INVOX account password was updated on {timestamp}.\nAll previous active sessions have been signed out for your security.\n\n{warningTitle} {warning}\nSign in: {_adminBaseUrl}/portal/login\n\nINVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nSupport: {_supportEmail}" : string.Empty);

        return (subject, html, plainText);
    }

    public (string Subject, string HtmlBody, string PlainTextBody) RenderProjectStatusUpdateEmail(
        ProjectRequest request,
        string? note,
        string language)
    {
        var isAr = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase);
        var dir = isAr ? "rtl" : "ltr";
        var align = isAr ? "right" : "left";
        var oppAlign = isAr ? "left" : "right";
        var displayName = string.IsNullOrWhiteSpace(request.FullName)
            ? (isAr ? "عميلنا العزيز" : "Valued Client")
            : request.FullName.Trim();
        var safeName = WebUtility.HtmlEncode(displayName);
        var safeRef = WebUtility.HtmlEncode(request.ReferenceNumber);
        var safeScope = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(request.ProjectScope) ? request.ProjectType : request.ProjectScope);
        var trimmedNote = note?.Trim();
        var safeNote = string.IsNullOrWhiteSpace(trimmedNote) ? string.Empty : WebUtility.HtmlEncode(trimmedNote);
        var portalUrl = WebUtility.HtmlEncode($"{_adminBaseUrl}/portal?tab=projects");
        var siteUrl = WebUtility.HtmlEncode(_adminBaseUrl);

        var (statusLabel, accentColor, badgeBg, badgeFg, statusSummary) = request.Status switch
        {
            Invox.Domain.Enums.ProjectRequestStatus.New => isAr
                ? ("تم الاستلام (جديد)", "#2563eb", "#dbeafe", "#1e40af", "استلمنا طلب مشروعك بنجاح وسيبدأ فريقنا الهندسي في مراجعته خلال أقرب وقت.")
                : ("Received (New)", "#2563eb", "#dbeafe", "#1e40af", "We have received your project request and our engineering team will begin reviewing it shortly."),
            Invox.Domain.Enums.ProjectRequestStatus.InReview => isAr
                ? ("قيد المراجعة والدراسة", "#d97706", "#fef3c7", "#92400e", "فريقنا الهندسي يقوم حالياً بدراسة متطلبات مشروعك ونطاق التنفيذ تمهيداً للرد عليك بالتفاصيل.")
                : ("In Review", "#d97706", "#fef3c7", "#92400e", "Our engineering team is currently reviewing your project scope and technical requirements."),
            Invox.Domain.Enums.ProjectRequestStatus.Contacted => isAr
                ? ("تم التواصل", "#0891b2", "#cffafe", "#155e75", "تم التواصل معك بخصوص طلب مشروعك، ونحن جاهزون لاستكمال أي تفاصيل أو مناقشة الخطوات القادمة.")
                : ("Contacted", "#0891b2", "#cffafe", "#155e75", "We have reached out regarding your project request and are ready to discuss the next steps."),
            Invox.Domain.Enums.ProjectRequestStatus.InProgress => isAr
                ? ("قيد التنفيذ والتطوير", "#4f46e5", "#e0e7ff", "#3730a3", "بدأ فريقنا فعلياً في تنفيذ وتطوير مشروعك وفق الخطة المتفق عليها.")
                : ("In Progress", "#4f46e5", "#e0e7ff", "#3730a3", "Our team is actively developing your project according to the agreed plan."),
            Invox.Domain.Enums.ProjectRequestStatus.Completed => isAr
                ? ("مكتمل", "#059669", "#d1fae5", "#065f46", "يسعدنا إبلاغك بأن مشروعك قد اكتمل بنجاح. شكراً لثقتك في فريق INVOX.")
                : ("Completed", "#059669", "#d1fae5", "#065f46", "We are pleased to let you know that your project has been completed. Thank you for partnering with INVOX."),
            Invox.Domain.Enums.ProjectRequestStatus.Archived => isAr
                ? ("مؤرشف", "#64748b", "#f1f5f9", "#334155", "تم تحديث حالة طلب مشروعك إلى مؤرشف. يمكنك التواصل معنا في أي وقت لإعادة فتحه أو بدء طلب جديد.")
                : ("Archived", "#64748b", "#f1f5f9", "#334155", "Your project request has been archived. Feel free to reach out anytime to reopen it or start a new request."),
            _ => isAr
                ? (request.Status.ToString(), "#2563eb", "#dbeafe", "#1e40af", "تم تحديث حالة طلب مشروعك لدى فريق INVOX.")
                : (request.Status.ToString(), "#2563eb", "#dbeafe", "#1e40af", "Your project request status has been updated by the INVOX team.")
        };

        var subject = isAr
            ? $"تحديث حالة مشروعك ({request.ReferenceNumber}): {statusLabel} – INVOX"
            : $"Project Update ({request.ReferenceNumber}): {statusLabel} – INVOX";

        var badgeText = isAr ? "تحديث حالة المشروع" : "PROJECT STATUS UPDATE";
        var heading = isAr ? "متابعة جديدة لطلب مشروعك" : "Update on Your Project Request";
        var greeting = isAr ? $"مرحباً {safeName}،" : $"Hello {safeName},";
        var refLabel = isAr ? "رقم المرجع" : "Reference";
        var scopeLabel = isAr ? "الخدمة / النطاق" : "Project Scope";
        var statusRowLabel = isAr ? "الحالة الحالية" : "Current Status";
        var noteTitle = isAr ? "ملاحظة من الفريق:" : "Note from our team:";
        var ctaText = isAr ? "متابعة طلباتك في البوابة" : "Track in Client Portal";

        var noteHtml = !string.IsNullOrEmpty(safeNote)
            ? $@"<table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0;"">
                <tr>
                  <td style=""padding: 14px 16px; border-radius: 8px; background-color: #f8fafc; border-{align}: 4px solid {accentColor}; border-top: 1px solid #e2e8f0; border-bottom: 1px solid #e2e8f0; border-{oppAlign}: 1px solid #e2e8f0; color: #1e293b; font-size: 14px; line-height: 1.75;"">
                    <div style=""font-size: 12px; font-weight: 700; color: #475569; margin-bottom: 6px;"">{noteTitle}</div>
                    <div style=""white-space: pre-wrap;"">{safeNote}</div>
                  </td>
                </tr>
              </table>"
            : string.Empty;

        var supportLineHtml = !string.IsNullOrWhiteSpace(_supportEmail)
            ? (isAr
                ? $@"<p style=""margin: 6px 0 0 0; font-size: 12px; color: #64748b;"">هل لديك أي استفسار؟ راسلنا على <a href=""mailto:{WebUtility.HtmlEncode(_supportEmail)}"" style=""color: #1e3a63; text-decoration: none; font-weight: 600;"">{WebUtility.HtmlEncode(_supportEmail)}</a></p>"
                : $@"<p style=""margin: 6px 0 0 0; font-size: 12px; color: #64748b;"">Have questions? Reply or contact <a href=""mailto:{WebUtility.HtmlEncode(_supportEmail)}"" style=""color: #1e3a63; text-decoration: none; font-weight: 600;"">{WebUtility.HtmlEncode(_supportEmail)}</a></p>")
            : string.Empty;

        var footerBrand = isAr
            ? $@"© {DateTime.UtcNow.Year} <a href=""{siteUrl}"" style=""color: #1e3a63; text-decoration: none; font-weight: 700;"">INVOX Software Company</a>"
            : $@"© {DateTime.UtcNow.Year} <a href=""{siteUrl}"" style=""color: #1e3a63; text-decoration: none; font-weight: 700;"">INVOX Software Company</a>";

        var html = $@"<!DOCTYPE html>
<html lang=""{(isAr ? "ar" : "en")}"" dir=""{dir}"">
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <meta name=""color-scheme"" content=""light"">
  <meta name=""supported-color-schemes"" content=""light"">
  <title>{WebUtility.HtmlEncode(subject)}</title>
</head>
<body style=""margin: 0; padding: 0; background-color: #f1f5f9; font-family: 'Segoe UI', Tahoma, Arial, sans-serif; color: #0f172a; direction: {dir};"">
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #f1f5f9; padding: 32px 16px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""max-width: 560px; background-color: #ffffff; border: 1px solid #e2e8f0; border-radius: 16px; overflow: hidden;"">
          <tr>
            <td style=""background-color: #0f2342; padding: 28px 32px; text-align: {align}; border-bottom: 4px solid {accentColor};"">
              <span style=""display: inline-block; font-size: 24px; font-weight: 800; letter-spacing: 2px; color: #ffffff; direction: ltr;"">INVOX</span>
              <div style=""margin-top: 14px;"">
                <span style=""display: inline-block; padding: 4px 10px; border-radius: 999px; background-color: #1e3a63; color: #bfdbfe; font-size: 11px; font-weight: 700; letter-spacing: 0.6px;"">{badgeText}</span>
              </div>
              <h1 style=""margin: 12px 0 0 0; font-size: 21px; line-height: 1.4; font-weight: 700; color: #ffffff;"">{heading}</h1>
            </td>
          </tr>
          <tr>
            <td style=""padding: 32px; text-align: {align};"">
              <p style=""margin: 0 0 12px 0; font-size: 16px; color: #0f172a; font-weight: 700;"">{greeting}</p>
              <p style=""margin: 0 0 22px 0; font-size: 14px; color: #334155; line-height: 1.8;"">{WebUtility.HtmlEncode(statusSummary)}</p>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0; background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px;"">
                <tr>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #475569; border-bottom: 1px solid #e2e8f0;"">{refLabel}</td>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #0f172a; font-weight: 700; text-align: {oppAlign}; border-bottom: 1px solid #e2e8f0; font-family: 'Courier New', monospace; direction: ltr;"">{safeRef}</td>
                </tr>
                <tr>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #475569; border-bottom: 1px solid #e2e8f0;"">{scopeLabel}</td>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #0f172a; font-weight: 600; text-align: {oppAlign}; border-bottom: 1px solid #e2e8f0;"">{safeScope}</td>
                </tr>
                <tr>
                  <td style=""padding: 12px 16px; font-size: 13px; color: #475569;"">{statusRowLabel}</td>
                  <td style=""padding: 12px 16px; text-align: {oppAlign};"">
                    <span style=""display: inline-block; padding: 4px 12px; border-radius: 999px; background-color: {badgeBg}; color: {badgeFg}; font-size: 12px; font-weight: 700;"">{WebUtility.HtmlEncode(statusLabel)}</span>
                  </td>
                </tr>
              </table>

              {noteHtml}

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
                <tr>
                  <td align=""center"">
                    <a href=""{portalUrl}"" style=""display: inline-block; padding: 12px 28px; background-color: {accentColor}; color: #ffffff; text-decoration: none; font-size: 14px; font-weight: 700; border-radius: 8px;"">{ctaText}</a>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
          <tr>
            <td style=""background-color: #f8fafc; padding: 20px 32px; text-align: center; border-top: 1px solid #e2e8f0;"">
              <p style=""margin: 0; font-size: 12px; color: #64748b;"">{footerBrand}</p>
              {supportLineHtml}
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";

        var notePlain = !string.IsNullOrEmpty(trimmedNote)
            ? (isAr ? $"\nملاحظة من الفريق:\n{trimmedNote}\n" : $"\nNote from our team:\n{trimmedNote}\n")
            : string.Empty;

        var plainText = isAr
            ? $"مرحباً {displayName}،\n\n{statusSummary}\n\n- رقم المرجع: {request.ReferenceNumber}\n- الخدمة / النطاق: {(string.IsNullOrWhiteSpace(request.ProjectScope) ? request.ProjectType : request.ProjectScope)}\n- الحالة الحالية: {statusLabel}\n{notePlain}\nمتابعة الطلب: {_adminBaseUrl}/portal?tab=projects\n\nINVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nالدعم: {_supportEmail}" : string.Empty)
            : $"Hello {displayName},\n\n{statusSummary}\n\n- Reference: {request.ReferenceNumber}\n- Project Scope: {(string.IsNullOrWhiteSpace(request.ProjectScope) ? request.ProjectType : request.ProjectScope)}\n- Current Status: {statusLabel}\n{notePlain}\nTrack in Client Portal: {_adminBaseUrl}/portal?tab=projects\n\nINVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nSupport: {_supportEmail}" : string.Empty);

        return (subject, html, plainText);
    }

    public (string Subject, string HtmlBody, string PlainTextBody) RenderCustomClientEmail(
        string fullName,
        string subject,
        string body,
        string language)
    {
        var isAr = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase);
        var dir = isAr ? "rtl" : "ltr";
        var align = isAr ? "right" : "left";
        var displayName = string.IsNullOrWhiteSpace(fullName)
            ? (isAr ? "عميلنا العزيز" : "Valued Client")
            : fullName.Trim();
        var cleanSubject = subject.Trim();
        var cleanBody = body.Trim();
        var safeName = WebUtility.HtmlEncode(displayName);
        var safeSubject = WebUtility.HtmlEncode(cleanSubject);
        var safeBody = WebUtility.HtmlEncode(cleanBody);
        var portalUrl = WebUtility.HtmlEncode($"{_adminBaseUrl}/portal?tab=messages");
        var siteUrl = WebUtility.HtmlEncode(_adminBaseUrl);

        var badgeText = isAr ? "رسالة من فريق INVOX" : "MESSAGE FROM INVOX";
        var greeting = isAr ? $"مرحباً {safeName}،" : $"Hello {safeName},";
        var ctaText = isAr ? "عرض المحادثة والرد من البوابة" : "View & Reply in Client Portal";

        var supportLineHtml = !string.IsNullOrWhiteSpace(_supportEmail)
            ? (isAr
                ? $@"<p style=""margin: 6px 0 0 0; font-size: 12px; color: #64748b;"">تواصل معنا: <a href=""mailto:{WebUtility.HtmlEncode(_supportEmail)}"" style=""color: #1e3a63; text-decoration: none; font-weight: 600;"">{WebUtility.HtmlEncode(_supportEmail)}</a></p>"
                : $@"<p style=""margin: 6px 0 0 0; font-size: 12px; color: #64748b;"">Contact us: <a href=""mailto:{WebUtility.HtmlEncode(_supportEmail)}"" style=""color: #1e3a63; text-decoration: none; font-weight: 600;"">{WebUtility.HtmlEncode(_supportEmail)}</a></p>")
            : string.Empty;

        var footerBrand = isAr
            ? $@"© {DateTime.UtcNow.Year} <a href=""{siteUrl}"" style=""color: #1e3a63; text-decoration: none; font-weight: 700;"">INVOX Software Company</a>"
            : $@"© {DateTime.UtcNow.Year} <a href=""{siteUrl}"" style=""color: #1e3a63; text-decoration: none; font-weight: 700;"">INVOX Software Company</a>";

        var html = $@"<!DOCTYPE html>
<html lang=""{(isAr ? "ar" : "en")}"" dir=""{dir}"">
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <meta name=""color-scheme"" content=""light"">
  <meta name=""supported-color-schemes"" content=""light"">
  <title>{safeSubject}</title>
</head>
<body style=""margin: 0; padding: 0; background-color: #f1f5f9; font-family: 'Segoe UI', Tahoma, Arial, sans-serif; color: #0f172a; direction: {dir};"">
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color: #f1f5f9; padding: 32px 16px;"">
    <tr>
      <td align=""center"">
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""max-width: 560px; background-color: #ffffff; border: 1px solid #e2e8f0; border-radius: 16px; overflow: hidden;"">
          <tr>
            <td style=""background-color: #0f2342; padding: 28px 32px; text-align: {align}; border-bottom: 4px solid #2563eb;"">
              <span style=""display: inline-block; font-size: 24px; font-weight: 800; letter-spacing: 2px; color: #ffffff; direction: ltr;"">INVOX</span>
              <div style=""margin-top: 14px;"">
                <span style=""display: inline-block; padding: 4px 10px; border-radius: 999px; background-color: #1e3a63; color: #bfdbfe; font-size: 11px; font-weight: 700; letter-spacing: 0.6px;"">{badgeText}</span>
              </div>
              <h1 style=""margin: 12px 0 0 0; font-size: 20px; line-height: 1.4; font-weight: 700; color: #ffffff;"">{safeSubject}</h1>
            </td>
          </tr>
          <tr>
            <td style=""padding: 32px; text-align: {align};"">
              <p style=""margin: 0 0 16px 0; font-size: 16px; color: #0f172a; font-weight: 700;"">{greeting}</p>
              <div style=""margin: 0 0 26px 0; padding: 18px 20px; background-color: #f8fafc; border: 1px solid #e2e8f0; border-radius: 10px; font-size: 14px; color: #1e293b; line-height: 1.85; white-space: pre-wrap;"">{safeBody}</div>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
                <tr>
                  <td align=""center"">
                    <a href=""{portalUrl}"" style=""display: inline-block; padding: 12px 28px; background-color: #2563eb; color: #ffffff; text-decoration: none; font-size: 14px; font-weight: 700; border-radius: 8px;"">{ctaText}</a>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
          <tr>
            <td style=""background-color: #f8fafc; padding: 20px 32px; text-align: center; border-top: 1px solid #e2e8f0;"">
              <p style=""margin: 0; font-size: 12px; color: #64748b;"">{footerBrand}</p>
              {supportLineHtml}
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";

        var plainText = isAr
            ? $"مرحباً {displayName}،\n\n{cleanBody}\n\nعرض المحادثة والرد: {_adminBaseUrl}/portal?tab=messages\n\nINVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nالتواصل: {_supportEmail}" : string.Empty)
            : $"Hello {displayName},\n\n{cleanBody}\n\nView & reply in Client Portal: {_adminBaseUrl}/portal?tab=messages\n\nINVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nContact: {_supportEmail}" : string.Empty);

        return (cleanSubject, html, plainText);
    }
}
