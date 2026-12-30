using System.Net;
using System.Text;
using Invox.Application.Common.Interfaces;
using Invox.Application.Common.Models;
using Invox.Domain.Entities;
using Invox.Domain.Enums;
using Microsoft.Extensions.Options;

namespace Invox.Infrastructure.Services;

public class EmailTemplateService : IEmailTemplateService
{
    // Unified INVOX brand palette (#E63946 | #F1FAEE | #A8DADC | #457B9D | #1D3557)
    private const string NavyDark = "#0F1F35";
    private const string Navy = "#1D3557";
    private const string Cerulean = "#457B9D";
    private const string Ice = "#A8DADC";
    private const string Honeydew = "#F1FAEE";
    private const string SurfaceSoft = "#F7FCF6";
    private const string BorderSubtle = "#CFE3E5";
    private const string TextPrimary = "#1D3557";
    private const string TextSecondary = "#4A657A";
    private const string TextMuted = "#5F7A8E";
    private const string Coral = "#E63946";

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
        var refNumRaw = request.ReferenceNumber;
        var refNum = WebUtility.HtmlEncode(refNumRaw);
        var fullName = WebUtility.HtmlEncode(request.FullName);
        var companyName = string.IsNullOrWhiteSpace(request.CompanyName)
            ? "<em style=\"color: #5F7A8E;\">Not specified</em>"
            : $"<span dir=\"auto\" style=\"unicode-bidi: isolate;\">{WebUtility.HtmlEncode(request.CompanyName)}</span>";
        var email = WebUtility.HtmlEncode(request.Email);
        var phone = WebUtility.HtmlEncode(request.Phone);
        var projectType = WebUtility.HtmlEncode(request.ProjectType);
        var projectScope = WebUtility.HtmlEncode(request.ProjectScope);
        var complexity = WebUtility.HtmlEncode(request.Complexity.ToString());
        var description = WebUtility.HtmlEncode(request.ProjectDescription);
        var isReturning = request.IsReturningClient;
        var clientStatusLabel = isReturning ? "Returning Client" : "New Client";
        var clientBadgeBg = isReturning ? Cerulean : "#059669";
        var submissionTime = request.CreatedAtUtc.ToString("yyyy-MM-dd HH:mm:ss") + " UTC";
        var adminUrl = $"{_adminBaseUrl}/admin/project-requests?referenceNumber={request.ReferenceNumber}";
        var encodedAdminUrl = WebUtility.HtmlEncode(adminUrl);

        var featuresHtml = new StringBuilder();
        if (request.SelectedFeatures.Count > 0)
        {
            featuresHtml.Append("<ul style=\"margin: 0; padding-left: 20px; padding-right: 0; color: #1D3557; font-size: 14px; line-height: 1.7;\">");
            foreach (var feature in request.SelectedFeatures)
            {
                featuresHtml.Append($"<li dir=\"auto\" style=\"margin-bottom: 4px; unicode-bidi: isolate; overflow-wrap: anywhere;\">{WebUtility.HtmlEncode(feature)}</li>");
            }
            featuresHtml.Append("</ul>");
        }
        else
        {
            featuresHtml.Append("<span style=\"color: #5F7A8E; font-size: 13px;\">None selected</span>");
        }

        var headerExtraHtml =
            $@"<span style=""display: inline-block; padding: 4px 10px; border-radius: 999px; background-color: {clientBadgeBg}; color: #FFFFFF; font-size: 11px; font-weight: 700; margin-left: 6px; margin-bottom: 4px;"">{clientStatusLabel}</span>";

        var headerRefHtml =
            $@"<div style=""margin-top: 12px;"">
                <span dir=""ltr"" style=""display: inline-block; max-width: 100%; box-sizing: border-box; padding: 5px 12px; border-radius: 8px; background-color: rgba(255,255,255,0.12); border: 1px solid rgba(168,218,220,0.28); color: {Honeydew}; font-size: 12px; font-family: 'Courier New', Courier, monospace; letter-spacing: 0.4px; direction: ltr; unicode-bidi: isolate; word-break: break-all;"">{refNum}</span>
              </div>";

        var bodyHtml = $@"
              {SectionHeading("Client Contact Details", "left")}
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0; background-color: {SurfaceSoft}; border: 1px solid {BorderSubtle}; border-radius: 10px; border-collapse: separate; overflow: hidden;"">
                {DetailRow("Full Name", $"<span dir=\"auto\" style=\"unicode-bidi: isolate;\">{fullName}</span>", "left", bold: true, hasBottomBorder: true)}
                {DetailRow("Company", companyName, "left", hasBottomBorder: true)}
                {DetailRow("Email", $"<a href=\"mailto:{email}\" dir=\"ltr\" style=\"color: {Cerulean}; text-decoration: none; font-weight: 600; direction: ltr; unicode-bidi: isolate; word-break: break-all;\">{email}</a>", "left", hasBottomBorder: true)}
                {DetailRow("Phone", Ltr(phone), "left", hasBottomBorder: true)}
                {DetailRow("Submitted", Ltr(submissionTime), "left", muted: true, hasBottomBorder: false)}
              </table>

              {SectionHeading("Project Specification", "left")}
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0; background-color: {SurfaceSoft}; border: 1px solid {BorderSubtle}; border-radius: 10px; border-collapse: separate; overflow: hidden;"">
                {DetailRow("Project Type", $"<span dir=\"auto\" style=\"unicode-bidi: isolate;\">{projectType}</span>", "left", bold: true, hasBottomBorder: true)}
                {DetailRow("Scope", $"<span dir=\"auto\" style=\"unicode-bidi: isolate;\">{projectScope}</span>", "left", hasBottomBorder: true)}
                {DetailRow("Complexity", complexity, "left", bold: true, hasBottomBorder: false)}
              </table>

              {SectionHeading("Selected Features", "left")}
              <div style=""background-color: {SurfaceSoft}; border: 1px solid {BorderSubtle}; border-radius: 10px; padding: 14px 16px; margin: 0 0 22px 0; overflow-wrap: anywhere;"">
                {featuresHtml}
              </div>

              {SectionHeading("Project Description", "left")}
              <div dir=""auto"" style=""background-color: {SurfaceSoft}; border: 1px solid {BorderSubtle}; border-radius: 10px; padding: 14px 16px; color: {TextPrimary}; font-size: 14px; line-height: 1.75; white-space: pre-wrap; overflow-wrap: anywhere; word-break: break-word; unicode-bidi: isolate; margin: 0 0 24px 0;"">{description}</div>

              {CtaButton(encodedAdminUrl, "Open Request in Admin Dashboard &rarr;", Coral)}";

        var html = BuildEmailShell(
            isAr: false,
            title: $"New Project Inquiry - {refNumRaw}",
            preheader: $"{clientStatusLabel} • {request.ProjectType} • {refNumRaw}",
            badgeText: "NEW PROJECT INQUIRY",
            headerBadgeBg: Cerulean,
            headerBadgeFg: Honeydew,
            heading: "New Project Request Received",
            accentBarColor: Coral,
            bodyHtml: bodyHtml,
            footerNote: "Automated Operational Notification",
            includeSupportLine: false,
            headerExtraBadgeHtml: headerExtraHtml,
            headerAfterTitleHtml: headerRefHtml,
            maxWidth: 580);

        var featuresPlain = request.SelectedFeatures.Count > 0
            ? string.Join("\n", request.SelectedFeatures.Select(f => "* " + f))
            : "None selected";

        var plainText = $@"INVOX — NEW PROJECT INQUIRY
------------------------------------------------------------
Reference:     {request.ReferenceNumber}
Client Status: {clientStatusLabel}
Submitted:     {submissionTime}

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
{featuresPlain}

PROJECT DESCRIPTION
------------------------------------------------------------
{request.ProjectDescription}

OPEN IN ADMIN DASHBOARD
------------------------------------------------------------
{adminUrl}

© {DateTime.UtcNow.Year} INVOX Software Company — Automated Operational Notification";

        return (html, plainText);
    }

    public (string HtmlBody, string PlainTextBody) RenderContactMessageEmail(ContactMessage message)
    {
        var fullName = WebUtility.HtmlEncode(message.FullName);
        var email = WebUtility.HtmlEncode(message.Email);
        var phone = string.IsNullOrWhiteSpace(message.Phone)
            ? "<em style=\"color: #5F7A8E;\">Not provided</em>"
            : Ltr(WebUtility.HtmlEncode(message.Phone));
        var subject = WebUtility.HtmlEncode(message.Subject);
        var msgText = WebUtility.HtmlEncode(message.Message);
        var receivedAt = message.CreatedAtUtc.ToString("yyyy-MM-dd HH:mm:ss") + " UTC";
        var adminUrl = $"{_adminBaseUrl}/admin/contact-messages";
        var encodedAdminUrl = WebUtility.HtmlEncode(adminUrl);

        var bodyHtml = $@"
              {SectionHeading("Sender Information", "left")}
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0; background-color: {SurfaceSoft}; border: 1px solid {BorderSubtle}; border-radius: 10px; border-collapse: separate; overflow: hidden;"">
                {DetailRow("Sender Name", $"<span dir=\"auto\" style=\"unicode-bidi: isolate;\">{fullName}</span>", "left", bold: true, hasBottomBorder: true)}
                {DetailRow("Email", $"<a href=\"mailto:{email}\" dir=\"ltr\" style=\"color: {Cerulean}; text-decoration: none; font-weight: 600; direction: ltr; unicode-bidi: isolate; word-break: break-all;\">{email}</a>", "left", hasBottomBorder: true)}
                {DetailRow("Phone", phone, "left", hasBottomBorder: true)}
                {DetailRow("Subject", $"<span dir=\"auto\" style=\"unicode-bidi: isolate;\">{subject}</span>", "left", bold: true, hasBottomBorder: true)}
                {DetailRow("Received", Ltr(receivedAt), "left", muted: true, hasBottomBorder: false)}
              </table>

              {SectionHeading("Message Content", "left")}
              <div dir=""auto"" style=""background-color: {SurfaceSoft}; border: 1px solid {BorderSubtle}; border-radius: 10px; padding: 14px 16px; color: {TextPrimary}; font-size: 14px; line-height: 1.75; white-space: pre-wrap; overflow-wrap: anywhere; word-break: break-word; unicode-bidi: isolate; margin: 0 0 24px 0;"">{msgText}</div>

              {CtaButton(encodedAdminUrl, "Open Contact Messages &rarr;", Navy)}";

        var html = BuildEmailShell(
            isAr: false,
            title: $"New Contact Message - {message.Subject}",
            preheader: $"From {message.FullName}: {message.Subject}",
            badgeText: "DIRECT CONTACT MESSAGE",
            headerBadgeBg: "#2A4A73",
            headerBadgeFg: Ice,
            heading: "New Contact Form Message",
            accentBarColor: Ice,
            bodyHtml: bodyHtml,
            footerNote: "Automated Operational Notification",
            includeSupportLine: false,
            maxWidth: 580);

        var plainText = $@"INVOX — NEW CONTACT MESSAGE
------------------------------------------------------------
Received: {receivedAt}

SENDER INFORMATION
------------------------------------------------------------
Sender Name: {message.FullName}
Email:       {message.Email}
Phone:       {(string.IsNullOrWhiteSpace(message.Phone) ? "Not provided" : message.Phone)}
Subject:     {message.Subject}

MESSAGE CONTENT
------------------------------------------------------------
{message.Message}

OPEN IN ADMIN DASHBOARD
------------------------------------------------------------
{adminUrl}

© {DateTime.UtcNow.Year} INVOX Software Company — Automated Operational Notification";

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
        var align = isAr ? "right" : "left";
        var oppAlign = isAr ? "left" : "right";
        var displayName = string.IsNullOrWhiteSpace(fullName)
            ? (isAr ? "عميلنا العزيز" : "Valued User")
            : fullName.Trim();
        var safeName = WebUtility.HtmlEncode(displayName);
        var safeOtp = WebUtility.HtmlEncode(otpCode);
        var resetPageUrl = $"{_adminBaseUrl}/portal/forgot-password";
        var encodedResetUrl = WebUtility.HtmlEncode(resetPageUrl);

        var subject = isAr
            ? $"رمز التحقق لاستعادة كلمة المرور: {otpCode} – INVOX"
            : $"Your INVOX Verification Code: {otpCode} – Password Reset";

        var preheader = isAr
            ? $"رمز التحقق الخاص بك هو {otpCode} وصالح لمدة {ArabicMinutesLabel(expiryMinutes)}."
            : $"Your verification code is {otpCode} and expires in {expiryMinutes} minutes.";

        var badgeText = isAr ? "استعادة الحساب" : "ACCOUNT RECOVERY";
        var heading = isAr ? "رمز التحقق لإعادة تعيين كلمة المرور" : "Password Reset Verification Code";
        var greeting = isAr
            ? $"مرحباً <span dir=\"auto\" style=\"unicode-bidi: isolate;\">{safeName}</span>،"
            : $"Hello <span dir=\"auto\" style=\"unicode-bidi: isolate;\">{safeName}</span>,";
        var intro = isAr
            ? "تلقّينا طلباً لإعادة تعيين كلمة المرور الخاصة بحسابك في منصة <strong dir=\"ltr\" style=\"unicode-bidi: isolate;\">INVOX</strong>. أدخل رمز التحقق التالي لإكمال العملية بأمان:"
            : "We received a request to reset the password for your <strong>INVOX</strong> account. Enter the verification code below to continue securely:";

        var codeLabel = isAr ? "رمز التحقق (6 أرقام)" : "VERIFICATION CODE";
        var expiryLabel = isAr ? "صلاحية الرمز" : "Expires in";
        var expiryValue = isAr ? ArabicMinutesLabel(expiryMinutes) : $"{expiryMinutes} minutes";
        var usageLabel = isAr ? "الاستخدام" : "Usage";
        var usageValue = isAr ? "مرة واحدة فقط" : "Single use only";
        var tipLabel = isAr ? "تنبيه أمني" : "Security tip";
        var tipValue = isAr ? "لا تشارك هذا الرمز مع أي شخص" : "Never share this code with anyone";
        var ctaText = isAr ? "العودة لصفحة إدخال الرمز" : "Return to Reset Page";

        var googleNoteHtml = isGoogleOnlyAccount
            ? (isAr
                ? $@"<table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0;""><tr><td style=""padding: 14px 16px; border-radius: 10px; background-color: {Honeydew}; border: 1px solid {Ice}; border-right: 4px solid {Cerulean}; color: {Navy}; font-size: 13px; line-height: 1.75; text-align: right;""><strong>ملاحظة لحسابات <span dir=""ltr"" style=""unicode-bidi: isolate;"">Google</span>:</strong> هذا الحساب مسجّل عبر <span dir=""ltr"" style=""unicode-bidi: isolate;"">Google</span> ولا يحتوي على كلمة مرور محلية بعد. يمكنك الاستمرار بالدخول مباشرة بحساب <span dir=""ltr"" style=""unicode-bidi: isolate;"">Google</span>، أو استخدام الرمز أعلاه لإنشاء كلمة مرور محلية إضافية.</td></tr></table>"
                : $@"<table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0;""><tr><td style=""padding: 14px 16px; border-radius: 10px; background-color: {Honeydew}; border: 1px solid {Ice}; border-left: 4px solid {Cerulean}; color: {Navy}; font-size: 13px; line-height: 1.7; text-align: left;""><strong>Note for Google Sign-In accounts:</strong> This account uses Google Sign-In and does not have a local password yet. You can keep signing in directly with Google, or use the code above to set a local password.</td></tr></table>")
            : string.Empty;

        var safety = isAr
            ? "إذا لم تطلب إعادة تعيين كلمة المرور، يمكنك تجاهل هذه الرسالة بأمان ولن يتم تغيير أي بيانات في حسابك."
            : "If you did not request a password reset, you can safely ignore this email—your account remains unchanged.";

        var bodyHtml = $@"
              <p style=""margin: 0 0 12px 0; font-size: 16px; color: {TextPrimary}; font-weight: 700; line-height: 1.5;"">{greeting}</p>
              <p style=""margin: 0 0 24px 0; font-size: 14px; color: {TextSecondary}; line-height: 1.8;"">{intro}</p>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0; background-color: {SurfaceSoft}; border: 2px dashed {Cerulean}; border-radius: 12px;"">
                <tr>
                  <td class=""otp-cell"" style=""padding: 20px 14px; text-align: center;"">
                    <div style=""font-size: 11px; font-weight: 700; letter-spacing: {(isAr ? "0" : "0.8px")}; color: {TextMuted}; text-transform: uppercase; margin-bottom: 10px;"">{codeLabel}</div>
                    <div class=""otp-code"" dir=""ltr"" style=""font-family: 'Courier New', Courier, monospace; font-size: 34px; font-weight: 800; letter-spacing: 8px; text-indent: 8px; color: {Navy}; direction: ltr; unicode-bidi: isolate; line-height: 1.2;"">{safeOtp}</div>
                  </td>
                </tr>
              </table>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0; background-color: {SurfaceSoft}; border: 1px solid {BorderSubtle}; border-radius: 10px; border-collapse: separate; overflow: hidden;"">
                {SummaryPairRow(expiryLabel, expiryValue, align, oppAlign, hasBottomBorder: true)}
                {SummaryPairRow(usageLabel, usageValue, align, oppAlign, hasBottomBorder: true)}
                {SummaryPairRow(tipLabel, $"<span style=\"color: #B45309;\">{tipValue}</span>", align, oppAlign, hasBottomBorder: false)}
              </table>

              {googleNoteHtml}

              {CtaButton(encodedResetUrl, ctaText, Coral)}

              <p style=""margin: 22px 0 0 0; font-size: 13px; color: {TextMuted}; line-height: 1.75;"">{safety}</p>";

        var html = BuildEmailShell(
            isAr: isAr,
            title: subject,
            preheader: preheader,
            badgeText: badgeText,
            headerBadgeBg: "#2A4A73",
            headerBadgeFg: Ice,
            heading: heading,
            accentBarColor: Coral,
            bodyHtml: bodyHtml,
            footerNote: isAr ? "رسالة أمنية آلية" : "Automated security message",
            includeSupportLine: true,
            supportPrefixAr: "هل تحتاج مساعدة؟ تواصل معنا على",
            supportPrefixEn: "Need help? Contact us at",
            maxWidth: 560);

        var googleNotePlain = isGoogleOnlyAccount
            ? (isAr
                ? "\nملاحظة: حسابك مسجّل عبر Google ولا يحتوي على كلمة مرور محلية بعد. يمكنك الدخول بـ Google مباشرة أو استخدام هذا الرمز لإنشاء كلمة مرور محلية.\n"
                : "\nNote: This account uses Google Sign-In and does not have a local password yet. You can continue signing in with Google directly, or use this code to create a local password.\n")
            : string.Empty;

        var plainText = isAr
            ? $"مرحباً {displayName}،\n\nتلقّينا طلباً لإعادة تعيين كلمة المرور لحسابك في INVOX.\n\nرمز التحقق: {otpCode}\n- الصلاحية: {expiryValue}\n- الاستخدام: مرة واحدة فقط\n- لا تشارك هذا الرمز مع أي شخص\n{googleNotePlain}\nالعودة لصفحة إدخال الرمز:\n{resetPageUrl}\n\n{safety}\n\n© {DateTime.UtcNow.Year} INVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nالدعم: {_supportEmail}" : string.Empty)
            : $"Hello {displayName},\n\nWe received a request to reset the password for your INVOX account.\n\nVerification code: {otpCode}\n- Expires in: {expiryValue}\n- Usage: Single use only\n- Never share this code with anyone\n{googleNotePlain}\nReturn to reset page:\n{resetPageUrl}\n\n{safety}\n\n© {DateTime.UtcNow.Year} INVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nSupport: {_supportEmail}" : string.Empty);

        return (subject, html, plainText);
    }

    public (string Subject, string HtmlBody, string PlainTextBody) RenderPasswordChangedAlertEmail(
        string fullName,
        DateTime changedAtUtc,
        string language)
    {
        var isAr = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase);
        var align = isAr ? "right" : "left";
        var oppAlign = isAr ? "left" : "right";
        var displayName = string.IsNullOrWhiteSpace(fullName)
            ? (isAr ? "عميلنا العزيز" : "Valued User")
            : fullName.Trim();
        var safeName = WebUtility.HtmlEncode(displayName);
        var timestamp = changedAtUtc.ToString("yyyy-MM-dd HH:mm") + " UTC";
        var loginUrl = $"{_adminBaseUrl}/portal/login";
        var encodedLoginUrl = WebUtility.HtmlEncode(loginUrl);

        var subject = isAr
            ? "تنبيه أمني: تم تغيير كلمة المرور لحسابك – INVOX"
            : "Security Alert: Your INVOX Password Was Changed";

        var preheader = isAr
            ? $"تم تغيير كلمة المرور لحسابك في INVOX بتاريخ {timestamp}."
            : $"Your INVOX account password was changed on {timestamp}.";

        var badgeText = isAr ? "تنبيه أمني" : "SECURITY ALERT";
        var heading = isAr ? "تم تحديث كلمة المرور بنجاح" : "Your Account Password Was Changed";
        var greeting = isAr
            ? $"مرحباً <span dir=\"auto\" style=\"unicode-bidi: isolate;\">{safeName}</span>،"
            : $"Hello <span dir=\"auto\" style=\"unicode-bidi: isolate;\">{safeName}</span>,";
        var body = isAr
            ? "نؤكد لك أنه تم تحديث كلمة المرور الخاصة بحسابك في منصة <strong dir=\"ltr\" style=\"unicode-bidi: isolate;\">INVOX</strong> بنجاح، وتم تسجيل الخروج من جميع الجلسات القديمة تلقائياً لحماية حسابك."
            : "This confirms that the password for your <strong>INVOX</strong> account was updated successfully. All previous active sessions have been signed out automatically for your security.";
        var timeLabel = isAr ? "وقت التغيير" : "Changed at";
        var sessionsLabel = isAr ? "الجلسات السابقة" : "Previous sessions";
        var sessionsValue = isAr ? "تم إلغاؤها بالكامل" : "Signed out & revoked";
        var warningTitle = isAr ? "لم تقم بهذا التغيير؟" : "Didn't make this change?";
        var warning = isAr
            ? "إذا لم تكن أنت من غيّر كلمة المرور، يرجى إعادة تعيينها فوراً وتأمين بريدك الإلكتروني والتواصل مع فريق الدعم."
            : "If you did not make this change, please reset your password immediately, secure your email account, and contact our support team.";
        var ctaText = isAr ? "تسجيل الدخول لحسابك" : "Sign In to Your Account";

        var bodyHtml = $@"
              <p style=""margin: 0 0 12px 0; font-size: 16px; color: {TextPrimary}; font-weight: 700; line-height: 1.5;"">{greeting}</p>
              <p style=""margin: 0 0 22px 0; font-size: 14px; color: {TextSecondary}; line-height: 1.8;"">{body}</p>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0; background-color: {SurfaceSoft}; border: 1px solid {BorderSubtle}; border-radius: 10px; border-collapse: separate; overflow: hidden;"">
                {SummaryPairRow(timeLabel, Ltr(timestamp), align, oppAlign, hasBottomBorder: true)}
                {SummaryPairRow(sessionsLabel, $"<span style=\"color: #047857;\">{sessionsValue}</span>", align, oppAlign, hasBottomBorder: false)}
              </table>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 24px 0;"">
                <tr>
                  <td style=""padding: 14px 16px; border-radius: 10px; background-color: #FEF2F2; border: 1px solid #FECACA; border-{align}: 4px solid {Coral}; color: #991B1B; font-size: 13px; line-height: 1.75; text-align: {align};"">
                    <strong>{warningTitle}</strong><br />{warning}
                  </td>
                </tr>
              </table>

              {CtaButton(encodedLoginUrl, ctaText, Navy)}";

        var html = BuildEmailShell(
            isAr: isAr,
            title: subject,
            preheader: preheader,
            badgeText: badgeText,
            headerBadgeBg: "#5E2837",
            headerBadgeFg: "#FFD6DA",
            heading: heading,
            accentBarColor: Coral,
            bodyHtml: bodyHtml,
            footerNote: isAr ? "رسالة أمنية آلية" : "Automated security message",
            includeSupportLine: true,
            supportPrefixAr: "للدعم الفوري:",
            supportPrefixEn: "Immediate support:",
            maxWidth: 560);

        var plainText = isAr
            ? $"مرحباً {displayName}،\n\nتم تحديث كلمة المرور الخاصة بحسابك في INVOX بتاريخ {timestamp}.\nتم إلغاء جميع الجلسات السابقة لحماية حسابك.\n\n{warningTitle}\n{warning}\n\nتسجيل الدخول:\n{loginUrl}\n\n© {DateTime.UtcNow.Year} INVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nالدعم: {_supportEmail}" : string.Empty)
            : $"Hello {displayName},\n\nYour INVOX account password was updated on {timestamp}.\nAll previous active sessions have been signed out for your security.\n\n{warningTitle}\n{warning}\n\nSign in:\n{loginUrl}\n\n© {DateTime.UtcNow.Year} INVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nSupport: {_supportEmail}" : string.Empty);

        return (subject, html, plainText);
    }

    public (string Subject, string HtmlBody, string PlainTextBody) RenderProjectStatusUpdateEmail(
        ProjectRequest request,
        string? note,
        string language)
    {
        var isAr = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase);
        var align = isAr ? "right" : "left";
        var oppAlign = isAr ? "left" : "right";
        var displayName = string.IsNullOrWhiteSpace(request.FullName)
            ? (isAr ? "عميلنا العزيز" : "Valued Client")
            : request.FullName.Trim();
        var scopeRaw = string.IsNullOrWhiteSpace(request.ProjectScope) ? request.ProjectType : request.ProjectScope;
        var safeName = WebUtility.HtmlEncode(displayName);
        var safeRef = WebUtility.HtmlEncode(request.ReferenceNumber);
        var safeScope = WebUtility.HtmlEncode(scopeRaw);
        var trimmedNote = note?.Trim();
        var safeNote = string.IsNullOrWhiteSpace(trimmedNote) ? string.Empty : WebUtility.HtmlEncode(trimmedNote);
        var portalUrl = $"{_adminBaseUrl}/portal?tab=projects";
        var encodedPortalUrl = WebUtility.HtmlEncode(portalUrl);

        var (statusLabel, accentColor, badgeBg, badgeFg, statusSummary) = request.Status switch
        {
            ProjectRequestStatus.New => isAr
                ? ("تم الاستلام (جديد)", Cerulean, "#E4F3F1", Navy, "استلمنا طلب مشروعك بنجاح وسيبدأ فريقنا الهندسي في مراجعته خلال أقرب وقت.")
                : ("Received (New)", Cerulean, "#E4F3F1", Navy, "We have received your project request and our engineering team will begin reviewing it shortly."),
            ProjectRequestStatus.InReview => isAr
                ? ("قيد المراجعة والدراسة", "#D97706", "#FEF3C7", "#92400E", "فريقنا الهندسي يقوم حالياً بدراسة متطلبات مشروعك ونطاق التنفيذ تمهيداً للرد عليك بالتفاصيل.")
                : ("In Review", "#D97706", "#FEF3C7", "#92400E", "Our engineering team is currently reviewing your project scope and technical requirements."),
            ProjectRequestStatus.Contacted => isAr
                ? ("تم التواصل", "#0891B2", "#CFFAFE", "#155E75", "تم التواصل معك بخصوص طلب مشروعك، ونحن جاهزون لاستكمال أي تفاصيل أو مناقشة الخطوات القادمة.")
                : ("Contacted", "#0891B2", "#CFFAFE", "#155E75", "We have reached out regarding your project request and are ready to discuss the next steps."),
            ProjectRequestStatus.InProgress => isAr
                ? ("قيد التنفيذ والتطوير", Navy, "#E0ECF9", Navy, "بدأ فريقنا فعلياً في تنفيذ وتطوير مشروعك وفق الخطة المتفق عليها.")
                : ("In Progress", Navy, "#E0ECF9", Navy, "Our team is actively developing your project according to the agreed plan."),
            ProjectRequestStatus.Completed => isAr
                ? ("مكتمل", "#059669", "#D1FAE5", "#065F46", "يسعدنا إبلاغك بأن مشروعك قد اكتمل بنجاح. شكراً لثقتك في فريق INVOX.")
                : ("Completed", "#059669", "#D1FAE5", "#065F46", "We are pleased to let you know that your project has been completed. Thank you for partnering with INVOX."),
            ProjectRequestStatus.Archived => isAr
                ? ("مؤرشف", "#64748B", "#F1F5F9", "#334155", "تم تحديث حالة طلب مشروعك إلى مؤرشف. يمكنك التواصل معنا في أي وقت لإعادة فتحه أو بدء طلب جديد.")
                : ("Archived", "#64748B", "#F1F5F9", "#334155", "Your project request has been archived. Feel free to reach out anytime to reopen it or start a new request."),
            _ => isAr
                ? (request.Status.ToString(), Cerulean, "#E4F3F1", Navy, "تم تحديث حالة طلب مشروعك لدى فريق INVOX.")
                : (request.Status.ToString(), Cerulean, "#E4F3F1", Navy, "Your project request status has been updated by the INVOX team.")
        };

        var subject = isAr
            ? $"تحديث حالة مشروعك ({request.ReferenceNumber}): {statusLabel} – INVOX"
            : $"Project Update ({request.ReferenceNumber}): {statusLabel} – INVOX";

        var preheader = isAr
            ? $"حالة طلبك {request.ReferenceNumber}: {statusLabel}."
            : $"Request {request.ReferenceNumber} status: {statusLabel}.";

        var badgeText = isAr ? "تحديث حالة المشروع" : "PROJECT STATUS UPDATE";
        var heading = isAr ? "متابعة جديدة لطلب مشروعك" : "Update on Your Project Request";
        var greeting = isAr
            ? $"مرحباً <span dir=\"auto\" style=\"unicode-bidi: isolate;\">{safeName}</span>،"
            : $"Hello <span dir=\"auto\" style=\"unicode-bidi: isolate;\">{safeName}</span>,";
        var refLabel = isAr ? "رقم المرجع" : "Reference";
        var scopeLabel = isAr ? "الخدمة / النطاق" : "Project Scope";
        var statusRowLabel = isAr ? "الحالة الحالية" : "Current Status";
        var noteTitle = isAr ? "ملاحظة من الفريق:" : "Note from our team:";
        var ctaText = isAr ? "متابعة طلباتك في البوابة" : "Track in Client Portal";

        var noteHtml = !string.IsNullOrEmpty(safeNote)
            ? $@"<table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 24px 0;"">
                <tr>
                  <td style=""padding: 14px 16px; border-radius: 10px; background-color: {SurfaceSoft}; border-{align}: 4px solid {accentColor}; border-top: 1px solid {BorderSubtle}; border-bottom: 1px solid {BorderSubtle}; border-{oppAlign}: 1px solid {BorderSubtle}; color: {TextPrimary}; font-size: 14px; line-height: 1.75; text-align: {align};"">
                    <div style=""font-size: 12px; font-weight: 700; color: {TextSecondary}; margin-bottom: 6px;"">{noteTitle}</div>
                    <div dir=""auto"" style=""white-space: pre-wrap; overflow-wrap: anywhere; word-break: break-word; unicode-bidi: isolate;"">{safeNote}</div>
                  </td>
                </tr>
              </table>"
            : string.Empty;

        var statusPillHtml =
            $@"<span style=""display: inline-block; padding: 4px 12px; border-radius: 999px; background-color: {badgeBg}; color: {badgeFg}; font-size: 12px; font-weight: 700;"">{WebUtility.HtmlEncode(statusLabel)}</span>";

        var bodyHtml = $@"
              <p style=""margin: 0 0 12px 0; font-size: 16px; color: {TextPrimary}; font-weight: 700; line-height: 1.5;"">{greeting}</p>
              <p style=""margin: 0 0 22px 0; font-size: 14px; color: {TextSecondary}; line-height: 1.8;"">{WebUtility.HtmlEncode(statusSummary)}</p>

              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""margin: 0 0 22px 0; background-color: {SurfaceSoft}; border: 1px solid {BorderSubtle}; border-radius: 10px; border-collapse: separate; overflow: hidden;"">
                {SummaryPairRow(refLabel, $"<span dir=\"ltr\" style=\"font-family: 'Courier New', Courier, monospace; direction: ltr; unicode-bidi: isolate; word-break: break-all;\">{safeRef}</span>", align, oppAlign, hasBottomBorder: true)}
                {SummaryPairRow(scopeLabel, $"<span dir=\"auto\" style=\"unicode-bidi: isolate;\">{safeScope}</span>", align, oppAlign, hasBottomBorder: true)}
                {SummaryPairRow(statusRowLabel, statusPillHtml, align, oppAlign, hasBottomBorder: false)}
              </table>

              {noteHtml}

              {CtaButton(encodedPortalUrl, ctaText, accentColor)}";

        var html = BuildEmailShell(
            isAr: isAr,
            title: subject,
            preheader: preheader,
            badgeText: badgeText,
            headerBadgeBg: "#2A4A73",
            headerBadgeFg: Ice,
            heading: heading,
            accentBarColor: accentColor,
            bodyHtml: bodyHtml,
            footerNote: null,
            includeSupportLine: true,
            supportPrefixAr: "هل لديك أي استفسار؟ راسلنا على",
            supportPrefixEn: "Have questions? Reply or contact",
            maxWidth: 560);

        var notePlain = !string.IsNullOrEmpty(trimmedNote)
            ? (isAr ? $"\nملاحظة من الفريق:\n{trimmedNote}\n" : $"\nNote from our team:\n{trimmedNote}\n")
            : string.Empty;

        var plainText = isAr
            ? $"مرحباً {displayName}،\n\n{statusSummary}\n\n- رقم المرجع: {request.ReferenceNumber}\n- الخدمة / النطاق: {scopeRaw}\n- الحالة الحالية: {statusLabel}\n{notePlain}\nمتابعة الطلب:\n{portalUrl}\n\n© {DateTime.UtcNow.Year} INVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nالدعم: {_supportEmail}" : string.Empty)
            : $"Hello {displayName},\n\n{statusSummary}\n\n- Reference: {request.ReferenceNumber}\n- Project Scope: {scopeRaw}\n- Current Status: {statusLabel}\n{notePlain}\nTrack in Client Portal:\n{portalUrl}\n\n© {DateTime.UtcNow.Year} INVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nSupport: {_supportEmail}" : string.Empty);

        return (subject, html, plainText);
    }

    public (string Subject, string HtmlBody, string PlainTextBody) RenderCustomClientEmail(
        string fullName,
        string subject,
        string body,
        string language)
    {
        var isAr = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase);
        var align = isAr ? "right" : "left";
        var displayName = string.IsNullOrWhiteSpace(fullName)
            ? (isAr ? "عميلنا العزيز" : "Valued Client")
            : fullName.Trim();
        var cleanSubject = subject.Trim();
        var cleanBody = body.Trim();
        var safeName = WebUtility.HtmlEncode(displayName);
        var safeSubject = WebUtility.HtmlEncode(cleanSubject);
        var safeBody = WebUtility.HtmlEncode(cleanBody);
        var portalUrl = $"{_adminBaseUrl}/portal?tab=messages";
        var encodedPortalUrl = WebUtility.HtmlEncode(portalUrl);

        var badgeText = isAr ? "رسالة من فريق INVOX" : "MESSAGE FROM INVOX";
        var greeting = isAr
            ? $"مرحباً <span dir=\"auto\" style=\"unicode-bidi: isolate;\">{safeName}</span>،"
            : $"Hello <span dir=\"auto\" style=\"unicode-bidi: isolate;\">{safeName}</span>,";
        var ctaText = isAr ? "عرض المحادثة والرد من البوابة" : "View & Reply in Client Portal";

        var preheader = cleanBody.Length > 120 ? cleanBody[..120] + "…" : cleanBody;

        var bodyHtml = $@"
              <p style=""margin: 0 0 16px 0; font-size: 16px; color: {TextPrimary}; font-weight: 700; line-height: 1.5;"">{greeting}</p>
              <div dir=""auto"" style=""margin: 0 0 26px 0; padding: 18px 20px; background-color: {SurfaceSoft}; border: 1px solid {BorderSubtle}; border-{align}: 4px solid {Cerulean}; border-radius: 10px; font-size: 14px; color: {TextPrimary}; line-height: 1.85; white-space: pre-wrap; overflow-wrap: anywhere; word-break: break-word; unicode-bidi: isolate; text-align: {align};"">{safeBody}</div>

              {CtaButton(encodedPortalUrl, ctaText, Coral)}";

        var html = BuildEmailShell(
            isAr: isAr,
            title: cleanSubject,
            preheader: preheader,
            badgeText: badgeText,
            headerBadgeBg: "#2A4A73",
            headerBadgeFg: Ice,
            heading: safeSubject,
            headingAlreadyEncoded: true,
            accentBarColor: Cerulean,
            bodyHtml: bodyHtml,
            footerNote: null,
            includeSupportLine: true,
            supportPrefixAr: "تواصل معنا:",
            supportPrefixEn: "Contact us:",
            maxWidth: 560);

        var plainText = isAr
            ? $"مرحباً {displayName}،\n\n{cleanBody}\n\nعرض المحادثة والرد:\n{portalUrl}\n\n© {DateTime.UtcNow.Year} INVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nالتواصل: {_supportEmail}" : string.Empty)
            : $"Hello {displayName},\n\n{cleanBody}\n\nView & reply in Client Portal:\n{portalUrl}\n\n© {DateTime.UtcNow.Year} INVOX Software Company" + (!string.IsNullOrWhiteSpace(_supportEmail) ? $"\nContact: {_supportEmail}" : string.Empty);

        return (cleanSubject, html, plainText);
    }

    private string BuildEmailShell(
        bool isAr,
        string title,
        string preheader,
        string badgeText,
        string headerBadgeBg,
        string headerBadgeFg,
        string heading,
        string accentBarColor,
        string bodyHtml,
        string? footerNote,
        bool includeSupportLine,
        string supportPrefixAr = "",
        string supportPrefixEn = "",
        string headerExtraBadgeHtml = "",
        string headerAfterTitleHtml = "",
        bool headingAlreadyEncoded = false,
        int maxWidth = 560)
    {
        var lang = isAr ? "ar" : "en";
        var dir = isAr ? "rtl" : "ltr";
        var align = isAr ? "right" : "left";
        var safeTitle = WebUtility.HtmlEncode(title);
        var safePreheader = WebUtility.HtmlEncode(preheader);
        var safeHeading = headingAlreadyEncoded ? heading : WebUtility.HtmlEncode(heading);
        var siteUrl = WebUtility.HtmlEncode(_adminBaseUrl);

        var footerBrand = string.IsNullOrWhiteSpace(footerNote)
            ? $@"&copy; {DateTime.UtcNow.Year} <a href=""{siteUrl}"" dir=""ltr"" style=""color: {Navy}; text-decoration: none; font-weight: 700; unicode-bidi: isolate;"">INVOX Software Company</a>"
            : $@"&copy; {DateTime.UtcNow.Year} <a href=""{siteUrl}"" dir=""ltr"" style=""color: {Navy}; text-decoration: none; font-weight: 700; unicode-bidi: isolate;"">INVOX Software Company</a> &mdash; {WebUtility.HtmlEncode(footerNote)}";

        var supportLineHtml = includeSupportLine && !string.IsNullOrWhiteSpace(_supportEmail)
            ? $@"<p style=""margin: 6px 0 0 0; font-size: 12px; color: {TextMuted}; line-height: 1.6;"">{(isAr ? supportPrefixAr : supportPrefixEn)} <a href=""mailto:{WebUtility.HtmlEncode(_supportEmail)}"" dir=""ltr"" style=""color: {Cerulean}; text-decoration: none; font-weight: 600; direction: ltr; unicode-bidi: isolate; word-break: break-all;"">{WebUtility.HtmlEncode(_supportEmail)}</a></p>"
            : string.Empty;

        return $@"<!DOCTYPE html>
<html lang=""{lang}"" dir=""{dir}"">
<head>
  <meta charset=""utf-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <meta name=""color-scheme"" content=""light"">
  <meta name=""supported-color-schemes"" content=""light"">
  <title>{safeTitle}</title>
  <style>
    @media only screen and (max-width: 480px) {{
      .outer-pad {{ padding: 14px 10px !important; }}
      .header-pad {{ padding: 22px 18px !important; }}
      .body-pad {{ padding: 22px 18px !important; }}
      .footer-pad {{ padding: 16px 18px !important; }}
      .cta-btn {{ display: block !important; width: 100% !important; box-sizing: border-box !important; text-align: center !important; padding: 13px 16px !important; }}
      .otp-code {{ font-size: 28px !important; letter-spacing: 6px !important; text-indent: 6px !important; }}
      .pair-label {{ padding: 10px 12px !important; font-size: 12px !important; }}
      .pair-value {{ padding: 10px 12px !important; font-size: 12.5px !important; }}
    }}
  </style>
</head>
<body style=""margin: 0; padding: 0; background-color: {Honeydew}; font-family: 'Segoe UI', Tahoma, Arial, sans-serif; color: {TextPrimary}; direction: {dir}; -webkit-text-size-adjust: 100%;"">
  <div style=""display: none; max-height: 0; overflow: hidden; opacity: 0; mso-hide: all; font-size: 1px; line-height: 1px;"">{safePreheader}</div>
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color: {Honeydew};"">
    <tr>
      <td align=""center"" class=""outer-pad"" style=""padding: 28px 14px;"">
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""max-width: {maxWidth}px; background-color: #FFFFFF; border: 1px solid {BorderSubtle}; border-radius: 16px; overflow: hidden;"">
          <tr>
            <td class=""header-pad"" style=""background-color: {Navy}; padding: 26px 28px; text-align: {align}; border-bottom: 4px solid {accentBarColor};"">
              <div style=""font-size: 22px; font-weight: 800; letter-spacing: 2px; color: #FFFFFF; line-height: 1; direction: ltr; text-align: {align};"">INVOX</div>
              <div style=""margin-top: 12px;"">
                <span style=""display: inline-block; padding: 4px 10px; border-radius: 999px; background-color: {headerBadgeBg}; color: {headerBadgeFg}; font-size: 11px; font-weight: 700; letter-spacing: {(isAr ? "0" : "0.5px")}; margin-bottom: 4px;"">{badgeText}</span>{headerExtraBadgeHtml}
              </div>
              <h1 style=""margin: 10px 0 0 0; font-size: 20px; line-height: 1.4; font-weight: 700; color: #FFFFFF; overflow-wrap: anywhere;"">{safeHeading}</h1>
              {headerAfterTitleHtml}
            </td>
          </tr>
          <tr>
            <td class=""body-pad"" style=""padding: 28px; text-align: {align};"">
              {bodyHtml}
            </td>
          </tr>
          <tr>
            <td class=""footer-pad"" style=""background-color: {SurfaceSoft}; padding: 18px 24px; text-align: center; border-top: 1px solid {BorderSubtle};"">
              <p style=""margin: 0; font-size: 12px; color: {TextMuted}; line-height: 1.6;"">{footerBrand}</p>
              {supportLineHtml}
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";
    }

    private static string SectionHeading(string text, string align) =>
        $@"<h2 style=""margin: 0 0 10px 0; font-size: 11.5px; font-weight: 700; text-transform: uppercase; letter-spacing: 0.7px; color: {Cerulean}; text-align: {align};"">{text}</h2>";

    private static string DetailRow(
        string label,
        string valueHtml,
        string align,
        bool bold = false,
        bool muted = false,
        bool hasBottomBorder = true)
    {
        var border = hasBottomBorder ? $"border-bottom: 1px solid {BorderSubtle};" : string.Empty;
        var color = muted ? TextSecondary : TextPrimary;
        var weight = bold ? "700" : "500";
        return $@"<tr>
                  <td class=""pair-label"" width=""34%"" style=""padding: 11px 14px; font-size: 13px; color: {TextMuted}; vertical-align: top; text-align: {align}; {border}"">{label}</td>
                  <td class=""pair-value"" style=""padding: 11px 14px; font-size: 13.5px; color: {color}; font-weight: {weight}; vertical-align: top; text-align: {align}; overflow-wrap: anywhere; word-break: break-word; {border}"">{valueHtml}</td>
                </tr>";
    }

    private static string SummaryPairRow(
        string label,
        string valueHtml,
        string align,
        string oppAlign,
        bool hasBottomBorder)
    {
        var border = hasBottomBorder ? $"border-bottom: 1px solid {BorderSubtle};" : string.Empty;
        return $@"<tr>
                  <td class=""pair-label"" style=""padding: 11px 14px; font-size: 13px; color: {TextSecondary}; vertical-align: middle; text-align: {align}; {border}"">{label}</td>
                  <td class=""pair-value"" style=""padding: 11px 14px; font-size: 13px; color: {TextPrimary}; font-weight: 700; vertical-align: middle; text-align: {oppAlign}; overflow-wrap: anywhere; word-break: break-word; {border}"">{valueHtml}</td>
                </tr>";
    }

    private static string CtaButton(string hrefEncoded, string labelHtml, string bgColor) =>
        $@"<table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
                <tr>
                  <td align=""center"">
                    <a href=""{hrefEncoded}"" class=""cta-btn"" style=""display: inline-block; padding: 12px 28px; background-color: {bgColor}; color: #FFFFFF; text-decoration: none; font-size: 14px; font-weight: 700; border-radius: 8px; mso-padding-alt: 12px 28px;"">{labelHtml}</a>
                  </td>
                </tr>
              </table>";

    private static string Ltr(string encodedValue) =>
        $@"<span dir=""ltr"" style=""direction: ltr; unicode-bidi: isolate; display: inline-block;"">{encodedValue}</span>";

    private static string ArabicMinutesLabel(int minutes) => minutes switch
    {
        1 => "دقيقة واحدة من وقت الإرسال",
        2 => "دقيقتين من وقت الإرسال",
        >= 3 and <= 10 => $"{minutes} دقائق من وقت الإرسال",
        _ => $"{minutes} دقيقة من وقت الإرسال"
    };
}
