# دليل إعداد المصادقة: Google OAuth (PKCE/OIDC) واستعادة كلمة المرور عبر OTP

هذا الدليل يغطي كل خطوات الإعداد المطلوبة للتشغيل المحلي والإنتاج على **MonsterASP**.

---

## 1. جدول متغيرات البيئة

| اسم المتغير (Env) | المقابل في `appsettings` | وظيفته | أجيب قيمته منين | مثال وهمي | مطلوب؟ |
|---|---|---|---|---|---|
| `GOOGLE_CLIENT_ID` | `GoogleAuth:ClientId` | معرّف تطبيق Google OAuth | Google Cloud Console → Credentials | `123456-abc.apps.googleusercontent.com` | مطلوب (لو Google مفعّل) |
| `GOOGLE_CLIENT_SECRET` | `GoogleAuth:ClientSecret` | السر الخاص بـ Google لتبادل الكود | Google Cloud Console → Credentials | `GOCSPX-xxxxxxxxxxxx` | مطلوب (لو Google مفعّل) |
| `GOOGLE_REDIRECT_URI` | `GoogleAuth:RedirectUri` | رابط الـ callback المسجّل لدى Google | تضبطه وتطابقه في Google Console | `https://invoxapi.runasp.net/api/client-auth/google/callback` | مطلوب (لو Google مفعّل) |
| `GOOGLE_AUTH_ENABLED` | `GoogleAuth:Enabled` | تشغيل/تعطيل Google OAuth | إعداد يدوي (`true` / `false`) | `true` | اختياري (افتراضي `true`) |
| `APP_URL` | `App:FrontendUrl` | رابط الواجهة الأمامية لإعادة التوجيه | دومين الموقع | `https://invox-solutions.runasp.net` | مطلوب |
| `SESSION_SECRET` | `Jwt:SecretKey` | مفتاح توقيع JWT (32 حرف فأكثر) | توليد عشوائي آمن | `REPLACE_WITH_64_RANDOM_CHARS` | مطلوب |
| `DATABASE_URL` | `ConnectionStrings:DefaultConnection` | سلسلة اتصال SQL Server | MonsterASP / SQL Server | `Server=db;Database=invox;User Id=u;Password=p;Encrypt=True;` | مطلوب |
| `OTP_SECRET` | `Otp:SecretKey` | مفتاح HMAC-SHA256 لتجزئة OTP و reset tokens | توليد عشوائي آمن منفصل عن JWT | `REPLACE_WITH_64_RANDOM_HEX_CHARS` | مطلوب |
| `INVOX_SMTP_HOST` | `Email:SmtpHost` | خادم SMTP لمزود الإيميل | لوحة Brevo (أو مزودك) | `smtp-relay.brevo.com` | مطلوب |
| `INVOX_SMTP_PORT` | `Email:SmtpPort` | منفذ SMTP | لوحة Brevo | `587` | مطلوب |
| `INVOX_SMTP_USERNAME` | `Email:Username` | اسم مستخدم SMTP | لوحة Brevo → SMTP & API | `your-login@smtp-brevo.com` | مطلوب |
| `INVOX_SMTP_PASSWORD` | `Email:Password` | مفتاح SMTP | لوحة Brevo → SMTP & API | `xsmtpsib-xxxxxxxx` | مطلوب |
| `INVOX_EMAIL_FROM_ADDRESS` | `Email:FromAddress` | البريد المرسِل الموثّق | دومينك الموثّق عند Brevo | `no-reply@yourdomain.com` | مطلوب |
| `INVOX_EMAIL_FROM_NAME` | `Email:FromName` | اسم المرسِل الظاهر | اسم شركتك | `INVOX Software Company` | اختياري |
| `INVOX_EMAIL_ENABLE_SSL` | `Email:EnableSsl` | تفعيل STARTTLS/SSL | `true` في الإنتاج | `true` | اختياري |
| `INVOX_ALLOWED_ORIGINS` | `Cors:AllowedOrigins` | النطاقات المسموح لها بـ CORS | دومين الـ Frontend | `https://invox-solutions.runasp.net` | مطلوب |

> لتوليد أسرار عشوائية آمنة محلياً (PowerShell):
> ```powershell
> [Convert]::ToBase64String((1..48 | ForEach-Object { Get-Random -Maximum 256 }))
> ```

---

## 2. إعداد Google Cloud Console (OAuth 2.0 + PKCE/OIDC)

1. افتح **Google Cloud Console** → اختر مشروعك أو أنشئ مشروعاً جديداً.
2. انتقل إلى **APIs & Services → OAuth consent screen**:
   - اختر **External**.
   - أدخل اسم التطبيق (`INVOX`) وبريد الدعم (`support@yourdomain.com`) والشعار.
   - أضف النطاقات المصرّح بها (Authorized domains) مثل `runasp.net` أو دومينك الخاص.
   - أضف الـ Scopes الأساسية فقط: `openid`, `email`, `profile`.
   - أضف إيميلك في **Test users** أثناء الاختبار، ثم انشر التطبيق إلى **Production** عند الإطلاق.
3. انتقل إلى **APIs & Services → Credentials → Create Credentials → OAuth client ID**:
   - النوع: **Web application**.
   - **Authorized JavaScript origins**:
     - `http://localhost:4200`
     - `https://invox-solutions.runasp.net`
   - **Authorized redirect URIs** (يجب أن تطابق `GOOGLE_REDIRECT_URI` حرفياً!):
     - محلي: `http://localhost:5159/api/client-auth/google/callback`
     - إنتاج: `https://invoxapi.runasp.net/api/client-auth/google/callback`
4. انسخ `Client ID` و`Client Secret` واحفظهما فقط في `dotnet user-secrets` محلياً أو متغيرات البيئة / `appsettings.Production.json` على الاستضافة.

---

## 3. إعداد الإيميل (المقترح: Brevo SMTP) + SPF و DKIM

1. أنشئ حساباً في **Brevo** (باقة مجانية حتى 300 إيميل/يوم).
2. اذهب إلى **Senders, Domains & Dedicated IPs → Domains → Add a domain** وأضف دومين شركتك (لا تستخدم `@gmail.com` للإنتاج).
3. أضف سجلات DNS التالية لدى مزود الدومين (Cloudflare / Namecheap / إلخ):
   - **SPF (TXT)** على `@`:
     `v=spf1 include:spf.brevo.com ~all`
     *(إذا كان لديك SPF حالي، ادمج `include:spf.brevo.com` بداخله بدلاً من إنشاء سجل ثانٍ).*
   - **DKIM (TXT / CNAME)**: انسخ القيم الدقيقة التي يعطيك إياها Brevo لكل مفتاح (`mail._domainkey` أو `brevo1._domainkey` / `brevo2._domainkey`).
   - **DMARC (TXT)** على `_dmarc` (موصى به):
     `v=DMARC1; p=quarantine; rua=mailto:dmarc@yourdomain.com`
4. اضغط **Verify** في Brevo حتى تتحول كل السجلات إلى أخضر.
5. من **SMTP & API → SMTP** انسخ `SMTP Server` (`smtp-relay.brevo.com`), `Port` (`587`), `Login`, و`SMTP Key`.

---

## 4. ضبط المتغيرات على الاستضافة (MonsterASP)

1. انسخ قالب `deploy/appsettings.Production.template.json` إلى `appsettings.Production.json` على سيرفر الـ Backend (لا ترفعه إلى Git).
2. استبدل كل قيم `REPLACE_WITH_...` بالقيم الحقيقية (`Jwt:SecretKey`, `Otp:SecretKey`, `GoogleAuth:*`, `Email:*`, `WebPush:*`, `ConnectionStrings:DefaultConnection`).
3. تأكد أن **HTTPS** مفعّل على كلٍّ من Frontend (`https://invox-solutions.runasp.net`) وBackend (`https://invoxapi.runasp.net`).
4. تأكد أن `frontend/public/web.config` منشور مع ملفات Angular.

---

## 5. تشغيل الـ Migrations

- الـ migration **`AddGoogleOAuthAndPasswordResetOtp`** تُطبَّق **تلقائياً** عند تشغيل `Invox.API` عبر `dbContext.Database.MigrateAsync()`.
- للتطبيق اليدوي في بيئة محلية:
  ```powershell
  Push-Location backend\src\Invox.API
  dotnet tool run dotnet-ef database update --project ..\Invox.Infrastructure --startup-project .
  Pop-Location
  ```

---

## 6. الإعداد المحلي السريع للاختبار

```powershell
# حفظ مفاتيح التطوير محلياً بدون رفعها في Git
dotnet user-secrets set "Otp:SecretKey" "<RANDOM_64_CHARS>" --project backend\src\Invox.API\Invox.API.csproj
dotnet user-secrets set "GoogleAuth:ClientId" "<YOUR_DEV_CLIENT_ID>" --project backend\src\Invox.API\Invox.API.csproj
dotnet user-secrets set "GoogleAuth:ClientSecret" "<YOUR_DEV_CLIENT_SECRET>" --project backend\src\Invox.API\Invox.API.csproj
dotnet user-secrets set "GoogleAuth:RedirectUri" "http://localhost:5159/api/client-auth/google/callback" --project backend\src\Invox.API\Invox.API.csproj
```
*(في التطوير المحلي بدون SMTP، تُحفَظ رسائل OTP كملفات `.eml` داخل `backend/src/Invox.API/EmailDrop` ليمكنك فتحها وقراءة الرمز فوراً).*

---

## 7. خطوات الاختبار الحي (لما تضيف المفاتيح الحقيقية)

### Google OAuth:
1. افتح `/portal/login` واضغط **المتابعة بحساب Google**.
2. تأكد أن Google يوجّه إلى `/api/client-auth/google/callback` ثم يرجع إلى `/portal` ويزال `#exchange=...` من شريط العنوان.
3. جرّب الضغط على **Cancel** في صفحة Google → يجب أن ترجع رسالة "تم إلغاء تسجيل الدخول بحساب Google".
4. جرّب بحساب له إيميل محلي غير مؤكد (`EmailConfirmed = false`) → يجب أن يُمنع الربط التلقائي برسالة واضحة.

### استعادة كلمة المرور OTP:
1. افتح `/portal/forgot-password` وأدخل إيميل مسجّل → استلم كود 6 أرقام من بريدك (تحقق من عدم وصوله إلى Spam).
2. جرّب كود خطأ 5 مرات → يجب قفل الكود وطلب رمز جديد.
3. جرّب إعادة الإرسال قبل 60 ثانية → الزر معطّل بالعداد.
4. أدخل الكود الصحيح وغيّر كلمة المرور → تأكد من:
   - وصول إيميل التنبيه الأمني.
   - رفض أي JWT قديم (تسجيل الخروج من الجلسات القديمة فوراً).
   - إمكانية الدخول بكلمة المرور الجديدة.
