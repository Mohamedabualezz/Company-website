# دليل إعداد السيرفر والمصادقة (Gmail SMTP + الروابط الجديدة)

تم جمع كل الثوابت غير السرية في ملف واحد: [AppConfig.cs](file:///d:/Projects/Company-website/backend/src/Invox.Application/Common/Constants/AppConfig.cs)، ويتم استنتاج باقي القيم تلقائياً من `APP_URL` و`API_URL` و`EMAIL_FROM` / `COMPANY_EMAIL`.

- **الفرونت إند (Frontend)**: `https://invox.doasp.net`
- **الباك إند (Backend)**: `https://invoxbackend.flyasp.net`

---

## 1. جدول متغيرات السيرفر فقط

| الاسم | وظيفته | أجيب قيمته منين | مثال وهمي |
|---|---|---|---|
| `DATABASE_URL` | رابط اتصال SQL Server | لوحة الاستضافة / SQL Server | `Server=db.example;Database=invox;User Id=u;Password=p;Encrypt=True;` |
| `APP_URL` | رابط الواجهة الأمامية (يُستنتج منه JWT Audience وCORS وروابط الإيميل) | دومين الـ Frontend | `https://invox.doasp.net` |
| `API_URL` | رابط الـ Backend (يُستنتج منه JWT Issuer وGoogle Redirect URI) | دومين الـ Backend | `https://invoxbackend.flyasp.net` |
| `SESSION_SECRET` | مفتاح توقيع JWT (32+ حرف عشوائي) | توليد عشوائي آمن (الأمر بالأسفل) | `k8V2mQ9x...` |
| `OTP_SECRET` | مفتاح HMAC-SHA256 لتجزئة OTP و reset tokens (منفصل عن JWT) | توليد عشوائي آمن (الأمر بالأسفل) | `p3N7rT1w...` |
| `SMTP_HOST` | خادم SMTP (`smtp.gmail.com`) | إعداد Gmail SMTP | `smtp.gmail.com` |
| `SMTP_USERNAME` | بريد Gmail المرسِل | حساب Google الخاص بك | `your-email@gmail.com` |
| `SMTP_PASSWORD` | كلمة مرور التطبيق (App Password من 16 حرفاً، **ليست** كلمة سر Gmail) | Google Account → Security → App passwords | `abcd efgh ijkl mnop` |
| `EMAIL_FROM` | نفس بريد Gmail المرسِل | حساب Google الخاص بك | `your-email@gmail.com` |
| `COMPANY_EMAIL` | *(اختياري)* بريد استقبال طلبات العملاء (إن تُرك فارغاً يستخدم `EMAIL_FROM`) | بريدك الرسمي | `your-email@gmail.com` |
| `GOOGLE_CLIENT_ID` | *(اختياري)* معرّف Google OAuth (مع Secret لتفعيل Google) | Google Cloud Console → Credentials | `123456-abc.apps.googleusercontent.com` |
| `GOOGLE_CLIENT_SECRET` | *(اختياري)* السر الخاص بـ Google OAuth | Google Cloud Console → Credentials | `GOCSPX-xxxxxxxxxxxx` |
| `VAPID_PUBLIC_KEY` | *(اختياري)* المفتاح العام للـ Web Push (مع Private) | توليد VAPID keypair | `BMMLzqYD...` |
| `VAPID_PRIVATE_KEY` | *(اختياري)* المفتاح الخاص للـ Web Push | توليد VAPID keypair | `xxxxxxxx...` |
| `INVOX_FOUNDER_1/2/3_EMAIL` / `_PASSWORD` / `_NAME` | *(أول تأسيس لقاعدة بيانات فارغة فقط)* حسابات المؤسسين الثلاثة | تختارها أنت (كلمات مرور قوية) | `founder1@yourdomain.com` |

### قيم تُستنتج تلقائياً (لا تحتاج إضافتها على السيرفر)
- **Google Redirect URI** = `${API_URL}/api/client-auth/google/callback` → `https://invoxbackend.flyasp.net/api/client-auth/google/callback`
- **JWT Issuer** = `${API_URL}`
- **JWT Audience & CORS & Admin Links** = `${APP_URL}`
- **VAPID Subject** = `mailto:${COMPANY_EMAIL ?? EMAIL_FROM}`
- **Google / Web Push Enable flags** = تتفعل تلقائياً عند وجود زوج المفاتيح.

---

## 2. أوامر توليد المفاتيح العشوائية

```powershell
# SESSION_SECRET و OTP_SECRET
node -e "console.log('SESSION_SECRET=' + require('crypto').randomBytes(48).toString('base64url')); console.log('OTP_SECRET=' + require('crypto').randomBytes(48).toString('base64url'));"

# VAPID keypair للـ Web Push
node -e "const c=require('crypto').createECDH('prime256v1'); c.generateKeys(); console.log('VAPID_PUBLIC_KEY=' + c.getPublicKey().toString('base64url')); console.log('VAPID_PRIVATE_KEY=' + c.getPrivateKey().toString('base64url'));"
```

---

## 3. إعداد Gmail SMTP (App Password)

1. افتح حساب Google الذي سيُرسل الإيميلات → **Security**.
2. فعّل **2-Step Verification** (إلزامي لإنشاء App Password).
3. افتح **App passwords** → اختر اسماً مثل `INVOX` → انسخ كلمة المرور المكونة من 16 حرفاً (بدون مسافات) وضعها في `SMTP_PASSWORD`.
4. المنفذ (`587`) و`STARTTLS` مضبوطان تلقائياً في `AppConfig.Email`.
5. اجعل `SMTP_USERNAME` و`EMAIL_FROM` نفس بريد الـ Gmail.

> *ملاحظة للـ Production لاحقاً*: عند شراء دومين خاص أو تجاوز ~500 رسالة/يوم، يمكنك التبديل إلى **Brevo** (`smtp-relay.brevo.com`) مع `SPF / DKIM / DMARC` بتغيير نفس الـ 4 متغيرات فقط بدون أي تعديل في الكود.

---

## 4. إعداد Google Cloud Console (OAuth 2.0 + PKCE/OIDC)

1. افتح **APIs & Services → OAuth consent screen** ← اختر **External** ← أضف `openid`, `email`, `profile`.
2. أنشئ **OAuth 2.0 Client ID (Web application)**:
   - **Authorized JavaScript origins**:
     - `http://localhost:4200`
     - `https://invox.doasp.net`
   - **Authorized redirect URIs** (مطابق حرفياً لما يستنتجه الكود من `API_URL`):
     - محلي: `http://localhost:5159/api/client-auth/google/callback`
     - إنتاج: `https://invoxbackend.flyasp.net/api/client-auth/google/callback`
3. انسخ `Client ID` و`Client Secret` إلى `GOOGLE_CLIENT_ID` و`GOOGLE_CLIENT_SECRET`.

---

## 5. ضبط الاستضافة وتشغيل الـ Migrations

1. انسخ `deploy/appsettings.Production.template.json` إلى `appsettings.Production.json` على سيرفر الباك إند (أو اضبط نفس المتغيرات من لوحة التحكم)، **ولا ترفع الأسرار في Git أو `web.config`**.
2. تأكد من تفعيل **HTTPS** على كلٍّ من `https://invox.doasp.net` و`https://invoxbackend.flyasp.net` (ضروري للـ Web Push وGoogle OAuth).
3. الـ Migrations (`AddWebPushSubscriptions` و`AddGoogleOAuthAndPasswordResetOtp`) تُطبَّق تلقائياً عند أول تشغيل للـ Backend.
