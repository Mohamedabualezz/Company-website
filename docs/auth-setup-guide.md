# دليل إعداد السيرفر والمصادقة (النسخة المقلَّصة)

تم جمع كل الثوابت غير السرية في ملف واحد: [AppConfig.cs](file:///d:/Projects/Company-website/backend/src/Invox.Application/Common/Constants/AppConfig.cs)، ويتم استنتاج باقي القيم تلقائياً من `APP_URL` و`API_URL` و`EMAIL_FROM` / `COMPANY_EMAIL`.

---

## 1. جدول متغيرات السيرفر فقط

| الاسم | وظيفته | أجيب قيمته منين | مثال وهمي |
|---|---|---|---|
| `DATABASE_URL` | رابط اتصال SQL Server | لوحة MonsterASP / SQL Server | `Server=db.example;Database=invox;User Id=u;Password=p;Encrypt=True;` |
| `APP_URL` | رابط الواجهة الأمامية (يُستنتج منه JWT Audience وCORS وروابط الإيميل) | دومين الـ Frontend | `https://invox-solutions.runasp.net` |
| `API_URL` | رابط الـ Backend (يُستنتج منه JWT Issuer وGoogle Redirect URI) | دومين الـ Backend | `https://invoxapi.runasp.net` |
| `SESSION_SECRET` | مفتاح توقيع JWT (32 حرف فأكثر) | توليد عشوائي آمن (الأمر بالأسفل) | `k8V2mQ9x...` |
| `OTP_SECRET` | مفتاح HMAC-SHA256 لتجزئة OTP و reset tokens (منفصل عن JWT) | توليد عشوائي آمن (الأمر بالأسفل) | `p3N7rT1w...` |
| `SMTP_HOST` | خادم SMTP لمزود الإيميل (مطلوب في الإنتاج) | لوحة Brevo | `smtp-relay.brevo.com` |
| `SMTP_USERNAME` | اسم مستخدم SMTP (مطلوب في الإنتاج) | لوحة Brevo → SMTP & API | `login@smtp-brevo.com` |
| `SMTP_PASSWORD` | مفتاح/كلمة سر SMTP (مطلوب في الإنتاج) | لوحة Brevo → SMTP & API | `xsmtpsib-xxxxxxxx` |
| `EMAIL_FROM` | بريد الإرسال الموثّق SPF/DKIM (مطلوب في الإنتاج) | دومينك الموثّق في Brevo | `no-reply@yourdomain.com` |
| `COMPANY_EMAIL` | *(اختياري)* بريد استقبال طلبات العملاء (إن تُرك فارغاً يستخدم `EMAIL_FROM`) | بريدك الرسمي | `support@yourdomain.com` |
| `GOOGLE_CLIENT_ID` | *(اختياري)* معرّف Google OAuth (ضعه مع Secret لتفعيل Google) | Google Cloud Console → Credentials | `123456-abc.apps.googleusercontent.com` |
| `GOOGLE_CLIENT_SECRET` | *(اختياري)* السر الخاص بـ Google OAuth | Google Cloud Console → Credentials | `GOCSPX-xxxxxxxxxxxx` |
| `VAPID_PUBLIC_KEY` | *(اختياري)* المفتاح العام للـ Web Push (ضعه مع Private لتفعيل الإشعارات) | توليد VAPID keypair | `BMMLzqYD...` |
| `VAPID_PRIVATE_KEY` | *(اختياري)* المفتاح الخاص للـ Web Push | توليد VAPID keypair | `xxxxxxxx...` |
| `INVOX_FOUNDER_1/2/3_EMAIL` / `_PASSWORD` / `_NAME` | *(أول تأسيس فقط)* إنشاء حسابات المؤسسين الثلاثة على قاعدة بيانات فارغة | تختارها أنت (كلمات مرور قوية) | `founder1@yourdomain.com` |

### قيم تُستنتج تلقائياً (لا تحتاج إضافتها على السيرفر)
- **Google Redirect URI** = `${API_URL}/api/client-auth/google/callback`
- **JWT Issuer** = `${API_URL}`
- **JWT Audience & CORS & Admin Links** = `${APP_URL}`
- **VAPID Subject** = `mailto:${COMPANY_EMAIL ?? EMAIL_FROM}`
- **Google / Web Push Enable flags** = تتفعل تلقائياً عند وجود زوج المفاتيح.

---

## 2. أوامر توليد المفاتيح العشوائية

### `SESSION_SECRET` و `OTP_SECRET` (PowerShell)
```powershell
# SESSION_SECRET (64+ حرف عشوائي)
[Convert]::ToBase64String((1..48 | ForEach-Object { Get-Random -Maximum 256 }))

# OTP_SECRET (مفتاح مختلف تماماً)
[Convert]::ToBase64String((1..48 | ForEach-Object { Get-Random -Maximum 256 }))
```

### أو عبر Node.js (آمن تشفيرياً `crypto.randomBytes`):
```powershell
node -e "console.log('SESSION_SECRET=' + require('crypto').randomBytes(48).toString('base64url')); console.log('OTP_SECRET=' + require('crypto').randomBytes(48).toString('base64url'));"
```

### `VAPID_PUBLIC_KEY` و `VAPID_PRIVATE_KEY`:
```powershell
node -e "const c=require('crypto').createECDH('prime256v1'); c.generateKeys(); console.log('VAPID_PUBLIC_KEY=' + c.getPublicKey().toString('base64url')); console.log('VAPID_PRIVATE_KEY=' + c.getPrivateKey().toString('base64url'));"
```

---

## 3. إعداد Google Cloud Console

1. افتح **APIs & Services → OAuth consent screen** ← اختر **External** ← أضف `openid`, `email`, `profile`.
2. أنشئ **OAuth 2.0 Client ID (Web application)**:
   - **Authorized JavaScript origins**:
     - `http://localhost:4200`
     - `https://invox-solutions.runasp.net`
   - **Authorized redirect URIs** (نفس القيمة التي يستنتجها الكود تلقائياً من `API_URL`):
     - محلي: `http://localhost:5159/api/client-auth/google/callback`
     - إنتاج: `https://invoxapi.runasp.net/api/client-auth/google/callback`
3. انسخ `Client ID` و`Client Secret` إلى `GOOGLE_CLIENT_ID` و`GOOGLE_CLIENT_SECRET`.

---

## 4. إعداد Brevo SMTP و SPF / DKIM / DMARC

1. أضف دومين شركتك في **Brevo → Senders, Domains & Dedicated IPs → Domains**.
2. أضف سجلات DNS:
   - **SPF (TXT)** على `@`: `v=spf1 include:spf.brevo.com ~all`
   - **DKIM**: السجلات التي يظهرها Brevo (`brevo1._domainkey`, `brevo2._domainkey` أو `mail._domainkey`).
   - **DMARC (TXT)** على `_dmarc`: `v=DMARC1; p=quarantine; rua=mailto:dmarc@yourdomain.com`
3. اضغط **Verify** ثم انسخ `SMTP_HOST` (`smtp-relay.brevo.com`) و`SMTP_USERNAME` و`SMTP_PASSWORD`.

---

## 5. ضبط الاستضافة (MonsterASP) وتشغيل الـ Migrations

1. انسخ `deploy/appsettings.Production.template.json` إلى `appsettings.Production.json` على السيرفر واملأ القيم (لا ترفعه في Git).
2. فعّل **HTTPS** على الـ Frontend والـ Backend.
3. الـ Migrations تُطبَّق تلقائياً عند أول تشغيل للـ Backend via `MigrateAsync()`.
4. محلياً يمكنك ضبط المتغيرات داخل `dotnet user-secrets` فقط:
   ```powershell
   dotnet user-secrets set "APP_URL" "http://localhost:4200" --project backend\src\Invox.API\Invox.API.csproj
   dotnet user-secrets set "API_URL" "http://localhost:5159" --project backend\src\Invox.API\Invox.API.csproj
   dotnet user-secrets set "OTP_SECRET" "<RANDOM_SECRET>" --project backend\src\Invox.API\Invox.API.csproj
   ```
