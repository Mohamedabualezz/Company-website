# خطة تنفيذ الإصلاحات (Fix Plan) — منصة INVOX

**المبدأ:** ترتيب الإصلاحات حسب الخطورة والاعتمادية، وتجميع المشاكل التي تشترك في نفس السبب الجذري في خطوة تأسيسية واحدة بدلاً من الترقيع المتفرق.

---

## المجموعة 1 (Critical & High — التباين الحرج وجلسات المصادقة وسلامة البيانات)

### الخطوة 1.1: إصلاح التباين الحرج لأزرار الحالة في تفاصيل طلب المشروع (`QA-001`)
- **الملفات المتأثرة:**
  - `frontend/src/app/features/admin/project-requests/project-request-detail/project-request-detail.component.scss`
- **الإصلاح:** تعيين ألوان واضحة للوضعين الفاتح والداكن على `.btn-status-choice` و`:disabled` و`.current` (بما فيها عنوان الحالة والوصف والأيقونة) باستخدام متغيرات الثيم (`--admin-text`, `--admin-surface-2`, `--admin-accent-soft`) وتباين >= 4.5:1.
- **المخاطرة:** منخفضة.
- **التحقق:** فحص Playwright لنسبة التباين ولقطة شاشة في `ar-dark` و`en-dark`.

### الخطوة 1.2: إصلاح أرقام الترقيم المفقودة وتصميم/تعريب صفحة إدارة الأعمال (`QA-002`, `QA-003`, `QA-013`)
- **الملفات المتأثرة:**
  - `frontend/src/app/features/admin/project-requests/project-requests.component.scss`
  - `frontend/src/app/features/admin/project-requests/project-requests.component.html`
  - `frontend/src/app/features/admin/portfolio/portfolio-admin.component.html`
  - `frontend/src/app/features/admin/portfolio/portfolio-admin.component.scss`
  - `frontend/src/app/core/services/admin-i18n.service.ts`
- **الإصلاح:**
  - إظهار أرقام الصفحات في `.pagination-info strong` بلون عالي التباين في الوضع الفاتح والداكن.
  - تعريب كامل لـ `portfolio-admin.component.html` (شارة `مميز / Featured`، زر `حذف / Delete`، تذييل الترقيم وأزرار السابق/التالي، `title` و`aria-label`، وعناوين/حقول المودال)، مع `dir="ltr"` على `+N`.
  - إصلاح زر الحذف في الوضع الفاتح ليكون بأسلوب danger واضح ومتزن وليس أسود داكناً، وإصلاح تباين زر `"منشور"` في الوضع الفاتح (`#047857` على `#ECFDF5`).
  - منع التفاف شارات التصنيف الطويلة (`white-space: nowrap`) وتوسيط/تنسيق شارة `مميز`.
  - تحسين تسمية القائمة الجانبية في الوضع العربي لإزالة خلط `(Portfolio)`.
- **المخاطرة:** منخفضة–متوسطة (تغييرات قالب + CSS).
- **التحقق:** `npm.cmd run build` + `ng test` + لقطات Playwright في AR/EN × Light/Dark + 375px.

### الخطوة 1.3: توحيد تخزين جلسة العميل ومزامنة تسجيل الخروج بين التبويبات (`QA-006`)
- **الملفات المتأثرة:**
  - `frontend/src/app/core/services/client-auth.service.ts`
  - `frontend/src/app/core/services/admin-auth.service.ts`
- **الإصلاح:**
  - نقل جلسة العميل من `sessionStorage` إلى `localStorage` مع تنظيف أي مفاتيح قديمة في `sessionStorage` عند الخروج، ليظل العميل مسجلاً عند فتح تبويب ثانٍ.
  - إضافة مستمع لحدث `window.addEventListener('storage', ...)` في كل من `ClientAuthService` و`AdminAuthService` لمزامنة تسجيل الخروج/الدخول فوراً بين التبويبات.
  - عند تسجيل الدخول عبر `unifiedLogin` بأحد الدورين، يتم مسح جلسة الدور الآخر لمنع تداخل جلستين متزامنتين في نفس المتصفح.
- **المخاطرة:** متوسطة (تمس آلية الجلسات؛ نتحقق باختبارات الوحدة).
- **التحقق:** اختبارات `admin-auth.service.spec.ts` و`admin-guards.spec.ts` + اختبار Playwright بتبويبين.

### الخطوة 1.4: منع يتيم `ApplicationUser.ClientId` عند دمج أو حذف عميل (`QA-007`)
- **الملفات المتأثرة:**
  - `backend/src/Invox.Infrastructure/Services/AdminClientService.cs`
  - `backend/tests/Invox.IntegrationTests/Admin/ClientManagementAndRequestLinkingTests.cs`
- **الإصلاح:**
  - في `MergeClientsAsync`: إعادة ربط أي `ApplicationUser` يشير إلى `sourceClientId` ليشير إلى `targetClientId` قبل حذف `source`.
  - في `DeleteClientAsync`: تصفير `ApplicationUser.ClientId` لأي مستخدم مرتبط بالعميل المحذوف لمنع بقاء معرّف يتيم.
- **المخاطرة:** متوسطة (تؤثر على ربط الحسابات بالعملاء).
- **التحقق:** `dotnet test` + اختبار تكامل يثبت بقاء ارتباط المستخدم بعد الدمج.

---

## المجموعة 2 (High & Medium — أساس الترجمة i18n، العناوين، الـ Backend، ومانع FOUC)

### الخطوة 2.1: أساس تعريب أخطاء الـ Backend وتحديث الرسالة القديمة (`QA-004`, `QA-012`)
- **الملفات المتأثرة:**
  - `frontend/src/app/core/interceptors/auth.interceptor.ts`
  - `backend/src/Invox.API/Program.cs` (رسالة `429`)
  - `backend/src/Invox.API/Controllers/ClientAuthController.cs` (تحديث رسالة `"Please use the admin login."` وتعريب رسائل المصادقة الأساسية)
  - `backend/src/Invox.API/Middleware/GlobalExceptionHandlerMiddleware.cs`
  - `backend/src/Invox.API/Localization/ApiLocalizer.cs` (جديد)
- **الإصلاح:**
  - إرسال ترويسة `Accept-Language: ar` أو `en` تلقائياً في `authInterceptor` حسب لغة المستخدم النشطة.
  - إنشاء مساعد خفيف `ApiLocalizer.Pick(httpContext, en, ar)` لتعريب رسائل الخطأ الأساسية (`401`, `403`, `409`, `429`, `500`) مع الحفاظ على الإنجليزية كافتراضي لضمان عدم كسر أي اختبارات تكامل حالية!
- **المخاطرة:** منخفضة.
- **التحقق:** `dotnet test` + إعادة تشغيل `api-qa.js` (التحقق من نجاح `I18N-BE`).

### الخطوة 2.2: `TitleStrategy` ديناميكي لترجمة عناوين التبويب + منع FOUC (`QA-005`, `QA-010`)
- **الملفات المتأثرة:**
  - `frontend/src/index.html`
  - `frontend/src/app/core/services/localized-title.strategy.ts` (جديد)
  - `frontend/src/app/app.config.ts`
  - `frontend/src/app/app.routes.ts`
- **الإصلاح:**
  - إضافة سكربت inline صغير في `<head>` داخل `index.html` يقرأ `invox_theme_preference` (أو `prefers-color-scheme`) و`invox_lang` (أو لغة المتصفح) ويطبّق `data-theme`, `theme-*`, `lang`, `dir` فوراً قبل أول رسم لمنع الوميض (Flash).
  - إنشاء `LocalizedTitleStrategy` يحدّث `document.title` تلقائياً بالعربية أو الإنجليزية عند التنقل **وعند تبديل اللغة**.
- **المخاطرة:** منخفضة.
- **التحقق:** فحص Playwright لعناوين التبويب بالعربية (`TITLES IN AR`) وفحص `DOMContentLoaded` في الوضع الداكن والعربي.

### الخطوة 2.3: إصلاح ترجمة `web application` وتنسيق التواريخ وBiDi في بوابة العميل والإدارة (`QA-008`)
- **الملفات المتأثرة:**
  - `frontend/src/app/core/services/admin-i18n.service.ts`
  - `frontend/src/app/features/client/portal/client-portal.component.ts`
  - `frontend/src/app/features/client/portal/client-portal.component.html`
  - `frontend/src/app/features/admin/overview/overview.component.html`
  - `frontend/src/app/features/admin/project-requests/project-requests.component.html`
- **الإصلاح:**
  - توسيع `projectTypeLabel()` و`formatProjectType()` لدعم `'web application'`, `'Web Application'`, `'mobile application'`, إلخ.
  - استبدال عرض التاريخ في بوابة العميل بدالة `formatDate(iso)` تستخدم `Intl.DateTimeFormat(loc.isRtl() ? 'ar-EG' : 'en-US', ...)` مع `dir="auto"` على العناوين والأوصاف.
- **المخاطرة:** منخفضة.
- **التحقق:** إعادة تشغيل Playwright والتحقق من `/portal` و`/admin` بالعربية.

---

## المجموعة 3 (Medium & Low — التباين WCAG AA، الوصولية، والتنسيقات المتبقية)

### الخطوة 3.1: ضبط التباين (WCAG AA) في الوضعين الفاتح والداكن (`QA-009`)
- **الملفات المتأثرة:**
  - `frontend/src/styles.scss`
  - `frontend/src/app/shared/components/header/header.component.scss`
  - `frontend/src/app/features/client/portal/client-portal.component.scss`
  - `frontend/src/app/features/client/auth/client-auth.component.scss`
  - `frontend/src/app/features/admin/project-requests/project-requests.component.scss`
  - `frontend/src/app/features/admin/contact-messages/contact-messages.component.scss`
  - `frontend/src/app/features/admin/portfolio/portfolio-admin.component.scss`
- **الإصلاح:** رفع تباين الأزرار الأساسية في الوضع الداكن (`--admin-accent: #2563EB` بدلاً من `#3B82F6` → تباين `5.17:1`)، وتفتيح الروابط والتبويبات الزرقاء في الوضع الداكن إلى `#60A5FA`/`#93C5FD`، وتغميق نص زر اللغة في الوضع الفاتح إلى `#475569`.
- **المخاطرة:** منخفضة.
- **التحقق:** إعادة تشغيل فحص التباين في Playwright.

### الخطوة 3.2: إضافة ارتباط `label` / `aria-label` في `/admin/hero` وتعريب الـ `aria-label`/`placeholder` المتبقية (`QA-011`, `QA-012`)
- **الملفات المتأثرة:**
  - `frontend/src/app/features/admin/hero-settings/admin-hero-settings.component.html`
  - `frontend/src/app/shared/components/header/header.component.html`
  - `frontend/src/app/shared/components/footer/footer.component.html`
- **الإصلاح:** ربط حقول الإدخال بـ `id`/`for` و`aria-label` في `/admin/hero`، وتعريب `aria-label` و`title` الثابتة في الهيدر والفوتر.
- **المخاطرة:** منخفضة.
- **التحقق:** إعادة تشغيل Playwright وفحص `unlabeledInputs`.

---

## المرحلة 6: التحقق الشامل النهائي
1. تشغيل `dotnet test` (اختبارات الوحدة والتكامل)
2. تشغيل `npm.cmd run build` و`npx.cmd ng test --watch=false`
3. إعادة تشغيل Backend (لتحميل تعديلات الـ API) ثم إعادة تشغيل `api-qa.js` و`browser-qa.js`
4. مقارنة لقطات قبل/بعد والتحقق من عدم بقاء أي مشكلة Critical أو High.
