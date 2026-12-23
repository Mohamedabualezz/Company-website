# تقرير فحص الجودة والأمان وتجربة المستخدم (QA Report) — منصة INVOX

**تاريخ الفحص:** 2026-12-23  
**الفرع (Branch):** `qa/full-audit-and-fixes`  
**البيئة المحلية:** Frontend `http://localhost:4200` | Backend `http://localhost:5159` | قاعدة البيانات `localhost/InvoxDb`  
**حسابات الاختبار المنشأة (Test Accounts):**
- **Admin (Founder):** `qa-admin@invox.local` (`IsActive=True`, `Role=Founder`)
- **Active Client:** `qa-user@invox.local` (`IsActive=True`, `Role=Client`, لديه طلب مشروع ورسائل)
- **Empty Client:** `qa-empty@invox.local` (`IsActive=True`, `Role=Client`, بدون أي بيانات)
- **Disabled Client:** `qa-disabled@invox.local` (`IsActive=False`, `Role=Client`)

---

## 1. ملخص المرحلة الأولى (Discovery)

### الأدوار ومصفوفة الصلاحيات (Role × Action)
| الإجراء / المورد | زائر غير مسجل (Guest) | عميل (Client) | مؤسس / أدمن (Founder) |
| --- | :---: | :---: | :---: |
| تصفح الموقع العام (`/`، `/services`، `/projects`، `/clients`، `/founders`) | مسموح | مسموح | مسموح |
| إرسال طلب مشروع عام (`POST /api/project-requests`) | مسموح (Rate Limited) | مسموح | مسموح |
| إرسال رسالة تواصل عامة (`POST /api/contact`) | مسموح (Rate Limited) | مسموح | مسموح |
| إنشاء حساب عميل / تسجيل دخول موحّد (`POST /api/client-auth/*`) | مسموح (Rate Limited) | مسموح | مسموح (دخول Founder عبر `unified-login`) |
| بوابة العميل: الملف الشخصي والأفاتار (`GET/PUT /api/client-portal/profile`) | 401 | مسموح (خاص به فقط) | 403 |
| بوابة العميل: عرض وإنشاء طلبات المشاريع (`GET/POST /api/client-portal/projects`) | 401 | مسموح (خاص به فقط) | 403 |
| بوابة العميل: عرض وإرسال الرسائل (`GET/POST /api/client-portal/messages`) | 401 | مسموح (مقيّد بملكيته للمشروع) | 403 |
| لوحة الإدارة: الإحصائيات (`GET /api/admin/metrics`) | 401 | 403 | مسموح |
| لوحة الإدارة: طلبات المشاريع وتغيير الحالة (`/api/admin/project-requests/*`) | 401 | 403 | مسموح |
| لوحة الإدارة: العملاء والملاحظات الداخلية والدمج والرد (`/api/admin/clients/*`) | 401 | 403 | مسموح |
| لوحة الإدارة: رسائل التواصل (`/api/admin/contact-messages/*`) | 401 | 403 | مسموح |
| لوحة الإدارة: إدارة الأعمال ورفع الصور (`/api/admin/projects/*`) | 401 | 403 | مسموح |
| لوحة الإدارة: شعارات العملاء والمؤسسون والإعدادات (`/api/admin/showcase-clients`, `founders`, `site-settings`) | 401 | 403 | مسموح |
| لوحة الإدارة: الإشعارات المعزولة لكل مؤسس (`/api/admin/notifications/*`) | 401 | 403 | مسموح |

### الصفحات، النوافذ المنبثقة (Modals)، الإيميلات ونقاط النهاية
- **الصفحات العامة (8):** `/`، `/services`، `/projects`، `/projects/:slug`، `/clients`، `/founders`، `/contact`، `/start-project`.
- **صفحات المصادقة والبوابة (3):** `/portal/login`، `/portal/register`، `/portal` (ويتم تحويل `/admin/login` إلى `/portal/login`).
- **صفحات لوحة الإدارة (13):** `/admin`، `/admin/project-requests`، `/admin/project-requests/:id`، `/admin/clients`، `/admin/clients/:id`، `/admin/contact-messages`، `/admin/portfolio`، `/admin/our-clients`، `/admin/founders`، `/admin/hero`، `/admin/contact-info`، `/admin/notifications`، `/admin/settings`.
- **النوافذ المنبثقة (Modals/Drawers):** نافذة "ابدأ مشروعك" (`StartProjectModal`)، نوافذ إنشاء/تعديل/حذف المشاريع والعملاء والمؤسسين، نافذة تأكيد تسجيل الخروج، ودرج تفاصيل الطلب/الرسالة (Inspector Drawer).
- **الإيميلات (`EmailTemplateService`):** إيميل استلام طلب مشروع جديد (`RenderProjectRequestEmail`) وإيميل رسالة تواصل جديدة (`RenderContactMessageEmail`) — تُرسل للمؤسسين عبر Outbox Worker.

### غير مختبر (Not Tested) وسببه
- **استعادة كلمة المرور (Password Reset / Forgot Password):** لا توجد أي نقاط نهاية (endpoints) أو شاشات لاستعادة كلمة المرور في النظام الحالي. تم توثيقه كفجوة وظيفية ولم يتم اختراع مسار عمل غير مطلوب.
- **تسجيل الدخول عبر Google (Google OAuth):** يتطلب `GoogleAuth:ClientId` وحساب Google خارجي حقيقي (ممنوع استخدام حسابات طرف ثالث حقيقية).
- **إرسال SMTP الفعلي:** البيئة المحلية تستخدم `PickupDirectory: EmailDrop`، لذلك تم فحص قوالب الإيميل بالكود فقط.
- **تصديرات الملفات (Export CSV/PDF):** لا توجد ميزة تصدير ملفات في التطبيق.
- **اختبار الضغط/التزامن العالي وإسقاط الشبكة البطيئة (Slow 3G throttling):** تم اختبار محاكاة `rate limit` (429) وحالات الأخطاء والاستجابة، ولم يتم اختبار محاكاة انقطاع الشبكة أثناء رفع ملف كبير.

---

## 2. نتائج الأمان والصلاحيات (Security & RBAC)
نتيجة تشغيل `api-qa.js` (56 اختباراً آلياً):
- **جميع نقاط الإدارة الـ 11** أرجعت `401` بدون توكن و`403` لتوكن العميل.
- **حساب المؤسس** ممنوع من بوابة العميل (`403` على `/api/client-portal/profile`).
- **الحساب المعطّل (`qa-disabled@invox.local`)** مرفوض بـ `401`.
- **اختبار IDOR:** العميل الفارغ (`qa-empty`) مرفوض بـ `403` عند محاولة إرفاق رسالته برقم طلب مشروع يخص `qa-user`، ولا يرى أي مشاريع أو رسائل تخص غيره.
- **حماية XSS ورفع الملفات:** تم رفض روابط `javascript:` في `showcase-clients` و`projects` (`400`)، ورفض ملف SVG يحتوي على `<script>` (`400`)، ورفض ملف PNG مزيف الـ magic bytes (`400`).
- **CORS وترويسات الأمان:** رفض الأصول الخارجية غير المصرح بها، مع وجود `X-Content-Type-Options: nosniff` و`X-Frame-Options: SAMEORIGIN`.
- **Rate Limiting:** فعّال على مسارات المصادقة (`10 req/min/IP` ويرجع `429`).
- **الحماية في المتصفح (Route Guard):** عند دخول `qa-user` إلى `/admin` مباشرة تم تحويله تلقائياً إلى `/portal`.

---

## 3. قائمة المشاكل المكتشفة (Issues Log)

### QA-001 — أزرار تغيير الحالة غير مقروءة تماماً في الوضع الداكن (تباين 1.06:1)
- **الخطورة:** Critical
- **التصنيف:** UI/UX / Theme / Accessibility
- **الدور:** Admin
- **الصفحة:** `/admin/project-requests/:id`
- **اللغة والثيم:** AR/EN — Dark
- **خطوات التكرار:** سجّل الدخول كأدمن، فعّل الوضع الداكن، افتح أي طلب مشروع.
- **المتوقع vs الفعلي:** المتوقع نص فاتح واضح على أزرار الحالة (جديد / قيد المراجعة / ...). الفعلي نص أسود/رمادي داكن (`rgb(0,0,0)` و`rgba(16,16,16,0.3)`) على خلفية كحلية داكنة (`rgb(18,23,33)`) بنسبة تباين `1.06:1` إلى `1.27:1`.
- **الدليل:** مخرجات Playwright: `ratio: 1.06`, `fg: rgba(16,16,16,0.3)`, `bg: rgb(18,23,33)`.
- **السبب الجذري:** تجاوزات الوضع الداكن العامة أو أنماط `.btn-status-choice` لا تحدد `color` صريحاً للأزرار المعطّلة/النشطة في Dark Mode.

### QA-002 — نصوص إنجليزية ثابتة (Hardcoded) داخل شاشة إدارة الأعمال بالعربية + زر حذف أسود في الوضع الفاتح
- **الخطورة:** High
- **التصنيف:** i18n / Theme / Contrast
- **الدور:** Admin
- **الصفحة:** `/admin/portfolio`
- **اللغة والثيم:** AR — Light & Dark
- **خطوات التكرار:** حوّل اللغة للعربية، افتح `/admin/portfolio` في الوضع الفاتح والداكن (سطح مكتب و375px).
- **المتوقع vs الفعلي:**
  1. زر الحذف يعرض `"Delete"` بالإنجليزية وبخلفية سوداء داكنة في الوضع الفاتح.
  2. شارة `"Featured"` بالإنجليزية وتلتف بشكل مكسور داخل الشارة على الموبايل.
  3. تذييل الترقيم بالكامل بالإنجليزية (`Showing Page X of Y (Z total case studies)`، `← Previous`، `Next →`).
  4. زر الحالة `"منشور"` في الوضع الفاتح يعرض نصاً أخضر فاتحاً (`rgb(110,231,183)`) على خلفية بيضاء بنسبة تباين `1.52:1` غير مقروءة!
  5. نوافذ الإنشاء/التعديل والحذف تحتوي على عناوين وحقول إنجليزية ثابتة.
  6. رمز `+3` يظهر معكوساً كـ `3+` في RTL.
- **الدليل:** لقطتا `admin_admin_portfolio_ar_light_1440.png` و`admin_admin_portfolio_ar_dark_375.png` وتقرير `browser-qa-results.json`.
- **السبب الجذري:** عدم ربط أجزاء كبيرة من `portfolio-admin.component.html` بخدمة `AdminI18nService`، ووجود ألوان ثابتة في `portfolio-admin.component.scss` تتعارض مع ثيم الوضع الفاتح.

### QA-003 — أرقام الصفحات مفقودة/مخفية في ترقيم جدول طلبات المشاريع (`صفحة  /  (3)`)
- **الخطورة:** High
- **التصنيف:** Logic / UI / Visibility
- **الدور:** Admin
- **الصفحة:** `/admin/project-requests`
- **اللغة والثيم:** AR — Light
- **خطوات التكرار:** افتح `/admin/project-requests` بالعربية في الوضع الفاتح وانظر لأسفل الجدول.
- **المتوقع vs الفعلي:** المتوقع `صفحة 1 / 1 (3)`. الفعلي يظهر `صفحة  /  (3)` مع اختفاء الأرقام تماماً.
- **الدليل:** لقطة `admin_admin_project_requests_ar_light_1440.png`.
- **السبب الجذري:** تنسيق `strong` داخل `.pagination-info` في الوضع الفاتح (على الأرجح لون أبيض فوق خلفية بيضاء) أو خطأ عرض في `.pagination-footer`.

### QA-004 — عدم تعريب رسائل الأخطاء القادمة من الـ Backend (بما فيها 400/401/403/409/429)
- **الخطورة:** High
- **التصنيف:** i18n (Backend)
- **الدور:** الكل
- **الصفحة:** جميع نقاط API (خصوصاً المصادقة والنماذج)
- **اللغة والثيم:** AR — Light & Dark
- **خطوات التكرار:** أرسل طلباً خاطئاً مع الترويسة `Accept-Language: ar` (مثلاً `POST /api/client-auth/unified-login`).
- **المتوقع vs الفعلي:** المتوقع رسالة خطأ عربية عند إرسال `Accept-Language: ar`. الفعلي رسائل إنجليزية ثابتة مثل `"Too many requests. Please wait a moment and try again."` و`"Invalid email or password."` و`"Please use the admin login."`.
- **الدليل:** مخرجات `api-qa.js` (`I18N-BE => FAIL`).
- **السبب الجذري:** لا يوجد middleware أو خدمة ترجمة للأخطاء في الـ API، كما لا يرسل الـ Frontend ترويسة `Accept-Language` في `authInterceptor`.

### QA-005 — عناوين التبويب (`<title>`) إنجليزية دائماً في الوضع العربي
- **الخطورة:** High
- **التصنيف:** i18n
- **الدور:** الكل
- **الصفحة:** جميع المسارات في `app.routes.ts`
- **اللغة والثيم:** AR — Light & Dark
- **خطوات التكرار:** اختر اللغة العربية وتنقل بين `/`, `/services`, `/projects`, `/admin`.
- **المتوقع vs الفعلي:** المتوقع عنوان تبويب عربي لكل صفحة. الفعلي تبقى جميع العناوين بالإنجليزية مثل `Services – INVOX` و`Executive Overview – INVOX Founder Admin`.
- **الدليل:** مخرجات `TITLES IN AR` من `browser-qa-results.json`.
- **السبب الجذري:** استخدام خاصية `title` الثابتة في `app.routes.ts` بدون `TitleStrategy` مخصص يعتمد على `LocalizationService`.

### QA-006 — فقدان جلسة العميل عند فتح تبويب ثانٍ + عدم تعارض/تنظيف الجلسات عند تبديل الأدوار
- **الخطورة:** High
- **التصنيف:** Auth / Session / Multi-tab
- **الدور:** Client / Admin
- **الصفحة:** `/portal`, `/portal/login`, `/admin`
- **اللغة والثيم:** الكل
- **خطوات التكرار:** سجّل الدخول كعميل وافتح `/portal` في تبويب ثانٍ. أو سجّل الدخول كعميل ثم كأدمن في نفس المتصفح.
- **المتوقع vs الفعلي:** العميل يخسر جلسته في التبويب الثاني لأن `ClientAuthService` يستخدم `sessionStorage` بينما `AdminAuthService` يستخدم `localStorage`. كما لا يقوم `unifiedLogin` بمسح جلسة الدور الآخر، ولا توجد مزامنة لتسجيل الخروج بين التبويبات (`storage` event).
- **الدليل:** قراءة `client-auth.service.ts` (أسطر 79، 97، 128) و`admin-auth.service.ts` (أسطر 156–158).
- **السبب الجذري:** اختلاف آلية التخزين وعدم تصفية الجلسة السابقة أو ربط حدث `storage`.

### QA-007 — يتيم `ApplicationUser.ClientId` عند حذف أو دمج عميل في الإدارة
- **الخطورة:** High
- **التصنيف:** Data Integrity / Logic
- **الدور:** Admin → Client
- **الصفحة:** `/admin/clients` (`DeleteClientAsync` / `MergeClientsAsync`)
- **اللغة والثيم:** الكل
- **خطوات التكرار:** ادمج عميلاً مسجلاً (له حساب `ApplicationUser`) داخل عميل آخر، أو احذفه.
- **المتوقع vs الفعلي:** يتم تحديث `ApplicationUser.ClientId` ليشير إلى العميل الهدف عند الدمج (أو تصفيره/معالجته بأمان عند الحذف). الفعلي لا يقوم `AdminClientService` بتحديث `AspNetUsers.ClientId` مما يترك معرّفاً يتيماً وعند دخول العميل لاحقاً يُنشئ له `Client` جديد فارغ بدون تاريخه!
- **الدليل:** قراءة `AdminClientService.cs` (أسطر 235–320) وفحص قيود EF Core.
- **السبب الجذري:** غياب تحديث `ApplicationUser.ClientId` داخل منطق الدمج والحذف.

### QA-008 — عدم ترجمة نوع المشروع `web application` وتنسيق التواريخ بالإنجليزية ومشكلة BiDi في بوابة العميل والإدارة
- **الخطورة:** Medium
- **التصنيف:** i18n / RTL / BiDi
- **الدور:** Client & Admin
- **الصفحة:** `/portal`, `/admin`, `/admin/project-requests`, `/admin/clients/:id`
- **اللغة والثيم:** AR — Light & Dark
- **خطوات التكرار:** افتح `/portal` أو `/admin` بالعربية مع وجود طلب نوعه `web application` ووصف إنجليزي.
- **المتوقع vs الفعلي:**
  1. يظهر نوع المشروع بالإنجليزية `web application` بينما تظهر الأنواع الأخرى بالعربية (`تطبيق موبايل`، `منصة SaaS`).
  2. التاريخ يظهر بصيغة إنجليزية `Dec 23, 2026` في بوابة العميل.
  3. النقطة `.` في نهاية الوصف الإنجليزي تقفز إلى اليسار بسبب غياب `dir="auto"`.
- **الدليل:** لقطتا `client_portal_ar_dark_1440.png` و`admin_admin_ar_dark_1440.png`.
- **السبب الجذري:** نقص مفتاح `'web application'` في خريطة `projectTypeLabel`/`formatProjectType`، واستخدام Angular `date` pipe بدون `locale` عربي، وغياب `dir="auto"`.

### QA-009 — تباين ألوان ضعيف (WCAG AA) في عدة عناصر في الوضعين الفاتح والداكن
- **الخطورة:** Medium
- **التصنيف:** Accessibility / Theme / Contrast
- **الدور:** الكل
- **الصفحة:** Header، `/portal/login`، `/portal`، `/admin/*`، `/contact`
- **اللغة والثيم:** AR/EN — Light & Dark
- **المتوقع vs الفعلي:**
  1. روابط وتبويبات زرقاء (`#3768A8`) على خلفيات داكنة (`#161A22` / `#0F1218`) تعطي تباين `3.08:1` – `3.31:1` (أقل من 4.5:1).
  2. أزرار رئيسية `#3B82F6` مع نص أبيض في الوضع الداكن للإدارة تعطي تباين `3.68:1`.
  3. زر تبديل اللغة (`EN / عربي`) في الوضع الفاتح يعطي `4.27:1` (`#64748B` على `#EEF3F9`).
  4. رؤوس الجداول `#6B7280` على `#121216` في الوضع الداكن تعطي `3.87:1`.
- **الدليل:** مخرجات فحص التباين في `browser-qa-results.json`.
- **السبب الجذري:** قيم ألوان ثابتة لم تُعاير لتجاوز `4.5:1` للنصوص العادية.

### QA-010 — غياب سكربت تهيئة الثيم واللغة في `<head>` بـ `index.html` (احتمالية FOUC)
- **الخطورة:** Medium
- **التصنيف:** Theme / i18n / UX
- **الدور:** الكل
- **الصفحة:** `index.html`
- **اللغة والثيم:** AR — Dark
- **المتوقع vs الفعلي:** قراءة `localStorage` وتطبيق `data-theme`, `lang`, `dir` قبل أول عملية رسم (First Paint) دون انتظار تحميل حزمة Angular، مع احترام `prefers-color-scheme`. حالياً `index.html` يثبت `lang="en"` بدون `data-theme` أو سكربت مسبق.
- **الدليل:** قراءة `frontend/src/index.html`.
- **السبب الجذري:** الاعتماد الكلي على `ThemeService` و`LocalizationService` بعد إقلاع Angular.

### QA-011 — حقول إدخال بدون `label` أو `aria-label` في صفحة إعدادات الهيرو (`/admin/hero`)
- **الخطورة:** Medium
- **التصنيف:** Accessibility
- **الدور:** Admin
- **الصفحة:** `/admin/hero`
- **اللغة والثيم:** الكل
- **المتوقع vs الفعلي:** كل حقل إدخال يجب أن يرتبط بـ `<label for="...">` أو `aria-label`. الفعلي 8+ حقول نصية بدون ارتباط دلالي.
- **الدليل:** مخرجات `UNLABELED INPUTS` من `browser-qa-results.json`.
- **السبب الجذري:** غياب `id`/`for` أو `aria-label` في `admin-hero-settings.component.html`.

### QA-012 — نص متبقٍ باللغة الإنجليزية في عنوان القائمة الجانبية (`أعمالنا (Portfolio)`) وخصائص `placeholder`/`title`/`aria-label`
- **الخطورة:** Low
- **التصنيف:** i18n / RTL
- **الدور:** الكل
- **الصفحة:** `admin-layout`، `header`، `footer`، `admin-contact-info`، `admin-founders`، `admin-showcase-clients`، `founders`، `project-detail`
- **المتوقع vs الفعلي:** ترجمة كاملة للعناصر و`aria-label` و`title` و`placeholder` بدون خلط إنجليزي غير ضروري، وإزالة الكلمات الثابتة واستبدال `Please use the admin login.` في `ClientAuthController.cs` (لأن الدخول موحّد في `/portal/login`).
- **الدليل:** مخرجات `static-audit.js` + `ClientAuthController.cs:307`.

### QA-013 — التفاف شارات التصنيف الطويلة على سطرين في جدول الأعمال + إشعارات الإدارة مخزنة بالإنجليزية
- **الخطورة:** Low
- **التصنيف:** UI/UX / i18n
- **الدور:** Admin
- **الصفحة:** `/admin/portfolio`, `/admin/notifications`
- **المتوقع vs الفعلي:** إضافة `white-space: nowrap` لشارات التصنيف وتنسيق أفضل لشارة "مميز". بالنسبة للإشعارات المخزنة في قاعدة البيانات كنص إنجليزي مولّد مسبقاً، يُفضّل تنسيق النمط/البادئات في الواجهة دون تغيير النصوص التي أدخلها المستخدم.

### QA-014 — استخدام خصائص CSS فيزيائية (`left`/`right`) بدلاً من الخصائص المنطقية (`inline-start`/`inline-end`)
- **الخطورة:** Low
- **التصنيف:** RTL / Maintainability
- **الدور:** الكل
- **الصفحة:** عدة ملفات SCSS (موضّحة في `static-audit.json`)
- **المتوقع vs الفعلي:** استبدال تدريجي للخصائص المسببة لانقلاب غير دقيق عند التبديل بين LTR وRTL.

### QA-015 — قوالب الإيميل بالإنجليزية وLTR فقط
- **الخطورة:** Low
- **التصنيف:** i18n (Email)
- **الدور:** Admin (المستلمون)
- **الصفحة:** `EmailTemplateService.cs`
- **المتوقع vs الفعلي:** قوالب الإيميل تدعم الإنجليزية فقط بـ `text-align: left`. سيتم تجهيز دعم `lang`/RTL أو إبقاء التوافق دون كسر اختبارات `EmailTemplateServiceTests`.

---

## 4. جدول التغطية (Coverage Matrix)
| الشاشة / المسار | الدور | AR-Light | AR-Dark | EN-Light | EN-Dark | 375px | 768px |
| --- | --- | :---: | :---: | :---: | :---: | :---: | :---: |
| `/` (الرئيسية) | Public | Pass* | Pass* | Pass* | Pass* | Pass* | Pass* |
| `/services` | Public | Pass | Pass | Pass | Pass | Pass | Not Tested |
| `/projects` | Public | Pass | Pass | Pass | Pass | Pass | Pass |
| `/projects/:slug` | Public | Pass | Pass | Pass | Pass | Not Tested | Not Tested |
| `/clients` | Public | Pass | Pass | Pass | Pass | Not Tested | Not Tested |
| `/founders` | Public | Pass | Pass | Pass | Pass | Not Tested | Not Tested |
| `/contact` | Public | Fail (QA-009) | Pass | Pass | Pass | Pass | Pass |
| `/start-project` | Public | Pass | Pass | Pass | Pass | Pass | Not Tested |
| `/portal/login` | Public | Pass | Fail (QA-009) | Pass | Fail (QA-009) | Pass | Not Tested |
| `/portal/register` | Public | Pass | Fail (QA-009) | Pass | Fail (QA-009) | Not Tested | Not Tested |
| `/portal` (بيانات) | Client | Fail (QA-008) | Fail (QA-008, QA-009) | Pass | Fail (QA-009) | Fail (QA-008) | Not Tested |
| `/portal` (فارغ) | Empty Client | Not Tested | Pass | Not Tested | Not Tested | Not Tested | Not Tested |
| `/admin` | Admin | Fail (QA-008) | Fail (QA-008, QA-009) | Pass | Pass | Fail (QA-008) | Not Tested |
| `/admin/project-requests` | Admin | Fail (QA-003, QA-008) | Fail (QA-008, QA-009) | Pass | Pass | Fail (QA-008) | Not Tested |
| `/admin/project-requests/:id` | Admin | Pass | Fail (QA-001) | Pass | Fail (QA-001) | Not Tested | Not Tested |
| `/admin/clients` | Admin | Pass | Pass | Pass | Pass | Pass | Not Tested |
| `/admin/clients/:id` | Admin | Pass | Fail (QA-009) | Pass | Fail (QA-009) | Not Tested | Not Tested |
| `/admin/contact-messages` | Admin | Pass | Fail (QA-009) | Pass | Fail (QA-009) | Not Tested | Not Tested |
| `/admin/portfolio` | Admin | Fail (QA-002) | Fail (QA-002, QA-009) | Pass | Fail (QA-009) | Fail (QA-002) | Not Tested |
| `/admin/our-clients` | Admin | Pass | Pass | Pass | Pass | Not Tested | Not Tested |
| `/admin/founders` | Admin | Pass | Fail (QA-009) | Pass | Fail (QA-009) | Not Tested | Not Tested |
| `/admin/hero` | Admin | Fail (QA-011) | Fail (QA-011, QA-009) | Fail (QA-011) | Fail (QA-011) | Not Tested | Not Tested |
| `/admin/contact-info` | Admin | Pass | Fail (QA-009) | Pass | Fail (QA-009) | Not Tested | Not Tested |
| `/admin/notifications` | Admin | Fail (QA-013) | Fail (QA-013, QA-009) | Pass | Pass | Not Tested | Not Tested |
| `/admin/settings` | Admin | Pass | Fail (QA-009) | Pass | Fail (QA-009) | Not Tested | Not Tested |

\* ملاحظة: علامة `BROKEN_IMG` في تقرير Playwright الخام للصفحة الرئيسية كانت بسبب خاصية `loading="lazy"` للصور الموجودة أسفل الطية (below the fold) قبل التمرير، وقد تم التحقق بصرياً من تحميل جميع الصور بشكل سليم في لقطة `home_projects_section_after_ar_light.png` و`public_projects_ar_dark_1440.png`. كذلك تم استبعاد عبارة `عربي` في زر تبديل اللغة (`EN / عربي`) لأنها التسمية المقصودة لتغيير اللغة.
