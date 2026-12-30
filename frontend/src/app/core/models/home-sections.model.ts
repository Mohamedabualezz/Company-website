export interface EditableServiceCard {
  id: 'web' | 'mobile' | 'ai' | 'saas' | 'erp' | string;
  tagAr: string;
  tagEn: string;
  titleAr: string;
  titleEn: string;
  descriptionAr: string;
  descriptionEn: string;
  actionLabelAr: string;
  actionLabelEn: string;
  isVisible?: boolean;
}

export interface EditableServicePageItem {
  id: 'web' | 'mobile' | 'ai' | 'saas' | 'erp' | string;
  categoryAr: string;
  categoryEn: string;
  titleAr: string;
  titleEn: string;
  descriptionAr: string;
  descriptionEn: string;
  highlightsAr: string[];
  highlightsEn: string[];
  capabilitiesAr: string[];
  capabilitiesEn: string[];
  requestBtnAr: string;
  requestBtnEn: string;
  isVisible: boolean;
}

export interface EditableErpModuleItem {
  code: string;
  titleAr: string;
  titleEn: string;
  subtitleAr: string;
  subtitleEn: string;
  descAr: string;
  descEn: string;
  isVisible: boolean;
}

export interface EditableMethodologyStage {
  step: string;
  phaseAr: string;
  phaseEn: string;
  titleAr: string;
  titleEn: string;
  descAr: string;
  descEn: string;
  deliverableAr: string;
  deliverableEn: string;
  calloutAr: string;
  calloutEn: string;
  deliverableIcon: 'doc' | 'layout' | 'code' | 'rocket' | 'chart';
  calloutIcon: 'target' | 'pen' | 'code' | 'flask' | 'trending';
}

export interface EditableAssuranceItem {
  icon: 'code' | 'clock' | 'shield' | string;
  titleAr: string;
  titleEn: string;
}

export interface EditableAboutPillar {
  num: string;
  icon: 'compass' | 'trending' | 'handshake' | string;
  titleAr: string;
  titleEn: string;
  descAr: string;
  descEn: string;
}

export interface HomeSectionsContent {
  // Services cards & bottom custom CTA strip
  servicesCards: EditableServiceCard[];
  servicesCustomCtaAr: string;
  servicesCustomCtaEn: string;
  servicesCustomBtnAr: string;
  servicesCustomBtnEn: string;

  // Methodology 5 stages
  methodologyStages: EditableMethodologyStage[];

  // About INVOX assurances & pillars
  aboutAssurancesHeadingAr: string;
  aboutAssurancesHeadingEn: string;
  aboutAssurances: EditableAssuranceItem[];
  aboutPillars: EditableAboutPillar[];

  // Partners header
  partnersTitleAr: string;
  partnersTitleHighlightAr: string;
  partnersTitleEn: string;
  partnersTitleHighlightEn: string;
  partnersSubtitleAr: string;
  partnersSubtitleEn: string;

  // Bottom CTA microcopy
  ctaMicrocopyAr: string;
  ctaMicrocopyEn: string;

  // Hero reassuring microcopy
  heroMicrocopyAr: string;
  heroMicrocopyEn: string;

  // Full /services page content (controlled from Homepage Sections Hub)
  servicesPageTagAr: string;
  servicesPageTagEn: string;
  servicesPageTitleAr: string;
  servicesPageTitleEn: string;
  servicesPageSubtitleAr: string;
  servicesPageSubtitleEn: string;
  servicesPageItems: EditableServicePageItem[];
  servicesPageShowErpModules: boolean;
  servicesPageErpBadgeAr: string;
  servicesPageErpBadgeEn: string;
  servicesPageErpTitleAr: string;
  servicesPageErpTitleEn: string;
  servicesPageErpSubtitleAr: string;
  servicesPageErpSubtitleEn: string;
  servicesPageErpModules: EditableErpModuleItem[];
  servicesPageCtaTitleAr: string;
  servicesPageCtaTitleEn: string;
  servicesPageCtaSubtitleAr: string;
  servicesPageCtaSubtitleEn: string;
  servicesPageCtaBtnAr: string;
  servicesPageCtaBtnEn: string;

  // /projects page copy
  projectsPageTagAr: string;
  projectsPageTagEn: string;
  projectsPageTitleAr: string;
  projectsPageTitleEn: string;
  projectsPageSubtitleAr: string;
  projectsPageSubtitleEn: string;
  projectsPageFilterAllAr: string;
  projectsPageFilterAllEn: string;
  projectsPageFilterWebAr: string;
  projectsPageFilterWebEn: string;
  projectsPageFilterMobileAr: string;
  projectsPageFilterMobileEn: string;
  projectsPageFilterAiAr: string;
  projectsPageFilterAiEn: string;
  projectsPageFilterSaasAr: string;
  projectsPageFilterSaasEn: string;
  projectsPageFilterErpAr: string;
  projectsPageFilterErpEn: string;
  projectsPageViewBtnAr: string;
  projectsPageViewBtnEn: string;
  projectsPageEmptyTitleAr: string;
  projectsPageEmptyTitleEn: string;
  projectsPageEmptyDescAr: string;
  projectsPageEmptyDescEn: string;

  // /clients page copy
  clientsPageTagAr: string;
  clientsPageTagEn: string;
  clientsPageTitleAr: string;
  clientsPageTitleEn: string;
  clientsPageSubtitleAr: string;
  clientsPageSubtitleEn: string;
  clientsPageEmptyTitleAr: string;
  clientsPageEmptyTitleEn: string;
  clientsPageEmptyDescAr: string;
  clientsPageEmptyDescEn: string;
  clientsPageVisitBtnAr: string;
  clientsPageVisitBtnEn: string;

  // /founders page copy
  foundersPageTagAr: string;
  foundersPageTagEn: string;
  foundersPageTitleAr: string;
  foundersPageTitleEn: string;
  foundersPageSubtitleAr: string;
  foundersPageSubtitleEn: string;
  foundersPageEmptyTitleAr: string;
  foundersPageEmptyTitleEn: string;
  foundersPageEmptyDescAr: string;
  foundersPageEmptyDescEn: string;
  foundersPageEducationLabelAr: string;
  foundersPageEducationLabelEn: string;
  foundersPagePortfolioBtnAr: string;
  foundersPagePortfolioBtnEn: string;

  // /contact page copy
  contactPageTagAr: string;
  contactPageTagEn: string;
  contactPageTitleAr: string;
  contactPageTitleEn: string;
  contactPageSubtitleAr: string;
  contactPageSubtitleEn: string;
  contactPageChannelsTitleAr: string;
  contactPageChannelsTitleEn: string;
  contactPageChannelsDescAr: string;
  contactPageChannelsDescEn: string;
  contactPageConsultBadgeAr: string;
  contactPageConsultBadgeEn: string;
  contactPageConsultTitleAr: string;
  contactPageConsultTitleEn: string;
  contactPageConsultDescAr: string;
  contactPageConsultDescEn: string;
  contactPageBuilderBadgeAr: string;
  contactPageBuilderBadgeEn: string;
  contactPageBuilderTitleAr: string;
  contactPageBuilderTitleEn: string;
  contactPageBuilderDescAr: string;
  contactPageBuilderDescEn: string;
  contactPageBuilderBtnAr: string;
  contactPageBuilderBtnEn: string;
  contactPageFormTitleAr: string;
  contactPageFormTitleEn: string;
  contactPageFormDescAr: string;
  contactPageFormDescEn: string;
  contactPageFormBtnAr: string;
  contactPageFormBtnEn: string;
}

export const DEFAULT_HOME_SECTIONS: HomeSectionsContent = {
  servicesCards: [
    {
      id: 'web',
      tagAr: 'حلول الويب المتقدمة',
      tagEn: 'Web Solutions',
      titleAr: 'تطوير تطبيقات الويب',
      titleEn: 'Web Development',
      descriptionAr: 'تطبيقات ويب عصرية فائقة السرعة والأداء مصممة لتلبية متطلبات منشأتك وفق أعلى معايير الحماية وقابلية التوسع.',
      descriptionEn: 'Modern, high-performance web applications tailored to your business needs, engineered for maximum speed, security, and scalability.',
      actionLabelAr: 'استكشف الخدمة',
      actionLabelEn: 'Explore Service',
      isVisible: true
    },
    {
      id: 'mobile',
      tagAr: 'أنظمة iOS وأندرويد',
      tagEn: 'iOS & Android',
      titleAr: 'تطوير تطبيقات الهواتف',
      titleEn: 'Mobile App Development',
      descriptionAr: 'تطبيقات هواتف ذكية متكاملة تجمع بين الأداء الأصيل الفائق وسلاسة الاستخدام وقيمة تجارية ملموسة لمشروعك.',
      descriptionEn: 'Cross-platform mobile apps that deliver native fluid performance, intuitive UX, and real commercial business value.',
      actionLabelAr: 'استكشف الخدمة',
      actionLabelEn: 'Explore Service',
      isVisible: true
    },
    {
      id: 'ai',
      tagAr: 'استدلال ونماذج ذكية',
      tagEn: 'GenAI & Inference',
      titleAr: 'حلول الذكاء الاصطناعي',
      titleEn: 'AI Solutions',
      descriptionAr: 'أتمتة ذكية وتدفقات تعلم آلي متخصصة وحلول نماذج لغوية (LLM) دقيقة لتحسين كفاءة العمليات التشغيلية.',
      descriptionEn: 'Intelligent automation, tailored machine learning workflows, and LLM-powered interfaces to optimize enterprise operations.',
      actionLabelAr: 'استكشف الخدمة',
      actionLabelEn: 'Explore Service',
      isVisible: true
    },
    {
      id: 'saas',
      tagAr: 'معمارية سحابية مرنة',
      tagEn: 'Multi-Tenant Cloud',
      titleAr: 'تطوير منصات SaaS',
      titleEn: 'SaaS Development',
      descriptionAr: 'منصات سحابية متعددة المستأجرين مبنية بعزل بيانات محكم وإدارة اشتراكات مؤتمتة وقابلية توسع مرنة.',
      descriptionEn: 'Scalable and multi-tenant SaaS platforms engineered with isolated data schemas, subscription management, and elastic growth.',
      actionLabelAr: 'استكشف الخدمة',
      actionLabelEn: 'Explore Service',
      isVisible: true
    },
    {
      id: 'erp',
      tagAr: 'أنظمة تشغيل مركزية',
      tagEn: 'Enterprise Core',
      titleAr: 'أنظمة إدارة الأعمال (ERP)',
      titleEn: 'ERP & Business Systems',
      descriptionAr: 'أنظمة مؤسسية مخصصة (ERP، CRM، مخازن، محاسبة) صممت لتبسيط عملياتك التشغيلية ومضاعفة إنتاجية فرق العمل.',
      descriptionEn: 'Custom business systems (ERP, CRM, HRM, Inventory) built to streamline your internal operations, eliminate friction, and boost productivity.',
      actionLabelAr: 'استكشف الخدمة',
      actionLabelEn: 'Explore Service',
      isVisible: true
    }
  ],
  servicesCustomCtaAr: 'أو فكك من كل ده واطلب مشروعك على مزاجك',
  servicesCustomCtaEn: 'Or skip all of this and request your project your way',
  servicesCustomBtnAr: 'ابدأ مشروعك',
  servicesCustomBtnEn: 'Start a Project',

  methodologyStages: [
    {
      step: '01',
      phaseAr: 'المرحلة 01',
      phaseEn: 'Stage 01',
      titleAr: 'الاكتشاف والتحليل',
      titleEn: 'Discovery & Analysis',
      descAr: 'فهم أهداف العمل وتحديد المتطلبات بدقة من خلال جلسات تحليلية واضحة.',
      descEn: 'Understand business goals and define clear requirements through focused discovery sessions.',
      deliverableAr: 'وثيقة متطلبات النظام',
      deliverableEn: 'System Requirements Document',
      calloutAr: 'نبدأ بفهم فكرتك وأهدافك لتحويلها إلى متطلبات واضحة وقابلة للتنفيذ.',
      calloutEn: 'We start by understanding your idea and goals to turn them into a clear, actionable plan.',
      deliverableIcon: 'doc',
      calloutIcon: 'target'
    },
    {
      step: '02',
      phaseAr: 'المرحلة 02',
      phaseEn: 'Stage 02',
      titleAr: 'التصميم وهندسة الواجهات',
      titleEn: 'Design & User Experience',
      descAr: 'تصميم تجربة مستخدم مميزة وواجهات عصرية تضمن سهولة الاستخدام.',
      descEn: 'Craft modern interfaces and smooth user flows engineered to elevate customer engagement.',
      deliverableAr: 'تصاميم واجهات تفاعلية (UI/UX)',
      deliverableEn: 'Interactive UI/UX Prototypes',
      calloutAr: 'نصمم تجربة استخدام جذابة وبسيطة تناسب أهداف مشروعك.',
      calloutEn: 'We design an engaging, intuitive experience tailored to your business goals.',
      deliverableIcon: 'layout',
      calloutIcon: 'pen'
    },
    {
      step: '03',
      phaseAr: 'المرحلة 03',
      phaseEn: 'Stage 03',
      titleAr: 'التطوير والتنفيذ البرمجي',
      titleEn: 'Development & Build',
      descAr: 'تحويل التصاميم إلى نظام فعال وسريع بأعلى معايير الجودة والأمان.',
      descEn: 'Transform approved designs into a fast, secure, and scalable working platform.',
      deliverableAr: 'نسخة تعمل من النظام',
      deliverableEn: 'Working Core Platform',
      calloutAr: 'نقوم ببناء النظام وتنفيذ جميع الوظائف المطلوبة بجودة عالية.',
      calloutEn: 'We build your platform and deliver every required feature reliably.',
      deliverableIcon: 'code',
      calloutIcon: 'code'
    },
    {
      step: '04',
      phaseAr: 'المرحلة 04',
      phaseEn: 'Stage 04',
      titleAr: 'الاختبار والإطلاق للإنتاج',
      titleEn: 'Testing & Production Launch',
      descAr: 'اختبار شامل للنظام لضمان الجودة والأداء ثم إطلاقه للعمل بشكل رسمي.',
      descEn: 'Run thorough quality, performance, and security checks before going live seamlessly.',
      deliverableAr: 'نظام جاهز للاستخدام',
      deliverableEn: 'Production-Ready Platform',
      calloutAr: 'نختبر النظام بدقة لضمان الاستقرار والأداء قبل الإطلاق الرسمي.',
      calloutEn: 'We test every detail carefully to guarantee stability before launch.',
      deliverableIcon: 'rocket',
      calloutIcon: 'flask'
    },
    {
      step: '05',
      phaseAr: 'المرحلة 05',
      phaseEn: 'Stage 05',
      titleAr: 'الدعم والمراقبة والتحسين المستمر',
      titleEn: 'Support & Growth',
      descAr: 'متابعة أداء النظام وتقديم الدعم الفني والتحسينات المستمرة لنمو عملك.',
      descEn: 'Continuous monitoring, proactive updates, and feature upgrades as your business grows.',
      deliverableAr: 'استقرار وأداء أعلى للنظام',
      deliverableEn: 'Higher Stability & Performance',
      calloutAr: 'نستمر معك بعد الإطلاق عبر الدعم الفني والمراقبة والتحسين المستمر.',
      calloutEn: 'We stay with you post-launch with ongoing technical support and growth.',
      deliverableIcon: 'chart',
      calloutIcon: 'trending'
    }
  ],

  aboutAssurancesHeadingAr: 'ضماناتنا الفعلية مع كل عميل',
  aboutAssurancesHeadingEn: 'Concrete Guarantees for Every Client',
  aboutAssurances: [
    { icon: 'code', titleAr: 'ملكية كاملة للكود المصدري', titleEn: 'Full Source Code Ownership' },
    { icon: 'clock', titleAr: 'عروض تقدم أسبوعية مباشرة', titleEn: 'Weekly Live Progress Demos' },
    { icon: 'shield', titleAr: 'ضمان وصيانة واضحة بعد الإطلاق', titleEn: 'Post-Launch Warranty & SLA Support' }
  ],
  aboutPillars: [
    {
      num: '01',
      icon: 'compass',
      titleAr: 'تواصل مباشر مع المؤسسين والمهندسين',
      titleEn: 'Direct Access to the Founders',
      descAr: 'بدون وسطاء أو ضياع للمتطلبات — تتواصل مباشرة مع المهندسين والمؤسسين المسؤولين عن تصميم وتنفيذ مشروعك.',
      descEn: 'No account-manager layers or lost requirements — you collaborate directly with the senior engineers architecting your product.'
    },
    {
      num: '02',
      icon: 'trending',
      titleAr: 'معمارية مرنة جاهزة للتوسع والنمو',
      titleEn: 'Modular Architecture Built to Scale',
      descAr: 'كود نظيف وواجهات API موثقة وبنية سحابية منظمة تستوعب زيادة العملاء والفروع والتكاملات المستقبلية بسلاسة.',
      descEn: 'Clean codebases, documented APIs, and automated deployment pipelines ready for more users, branches, and integrations.'
    },
    {
      num: '03',
      icon: 'handshake',
      titleAr: 'وضوح كامل في المواعيد والملكية',
      titleEn: 'Transparent Milestones & Ownership',
      descAr: 'نطاق عمل محدد، تسليمات مرحلية منتظمة، تسليم كامل للمستودع البرمجي، ودعم فني سريع بعد الإطلاق الرسمي.',
      descEn: 'Clear scope, predictable sprint deliveries, full repository ownership on handover, and responsive maintenance after launch.'
    }
  ],

  partnersTitleAr: 'شركاؤنا في',
  partnersTitleHighlightAr: 'النجاح والتطوير',
  partnersTitleEn: 'Our Trusted',
  partnersTitleHighlightEn: 'Partners',
  partnersSubtitleAr: 'نتعاون مع نخبة من الشركات والتقنيات الرائدة لتقديم حلول رقمية موثوقة ومتكاملة تواكب طموحك.',
  partnersSubtitleEn: 'We collaborate with leading organizations and technology providers to deliver resilient, future-ready solutions.',

  ctaMicrocopyAr: 'استشارة مجانية • رد خلال 24 ساعة',
  ctaMicrocopyEn: 'Free consultation • Reply within 24h',

  heroMicrocopyAr: 'استشارة مجانية • رد خلال 24 ساعة • بدون أي التزام',
  heroMicrocopyEn: 'Free consultation • Reply within 24 hours • No commitment',

  // Full /services page defaults
  servicesPageTagAr: 'مجالات الهندسة المتخصصة',
  servicesPageTagEn: 'Specialized Capabilities',
  servicesPageTitleAr: 'خدمات هندسة البرمجيات المتكاملة',
  servicesPageTitleEn: 'End-to-End Software Engineering Services',
  servicesPageSubtitleAr: 'نختص في خمسة مجالات هندسية رئيسية، مقدمين العمق المعماري، والأمان الصارم، وتجربة المستخدم الحديثة التي تضمن تفوق عملك.',
  servicesPageSubtitleEn: 'We specialize in five core software engineering domains, providing the architectural depth, security rigor, and modern UX your business requires to lead.',
  servicesPageItems: [
    {
      id: 'web',
      categoryAr: 'تطوير الويب',
      categoryEn: 'Web Engineering',
      titleAr: 'تطوير تطبيقات ومواقع الويب',
      titleEn: 'Web Development',
      descriptionAr: 'مواقع وتطبيقات ويب سريعة وآمنة ومتوافقة مع محركات البحث، بدءاً من مواقع الشركات وصفحات الهبوط وحتى المتاجر والمنصات المتكاملة.',
      descriptionEn: 'Fast, secure, and SEO-ready web platforms—from corporate sites and landing pages to full-scale e-commerce and custom web apps.',
      highlightsAr: ['أداء فائق', 'حماية متقدمة', 'تصميم متجاوب', 'متوافق مع SEO'],
      highlightsEn: ['High Performance', 'Advanced Security', 'Responsive UI', 'SEO Ready'],
      capabilitiesAr: [
        'مواقع الشركات وصفحات الهبوط والبوابات الإلكترونية',
        'متاجر إلكترونية متكاملة مع بوابات الدفع',
        'سرعة تحميل فائقة وتجاوب كامل مع كل الشاشات',
        'حماية متعددة الطبقات وبنية برمجية قابلة للتوسع'
      ],
      capabilitiesEn: [
        'Custom corporate websites, landing pages & web portals',
        'High-conversion e-commerce & payment integrations',
        'Sub-second performance & mobile-first responsiveness',
        'Multi-layer security, SSL & maintainable architecture'
      ],
      requestBtnAr: 'طلب هذه الخدمة',
      requestBtnEn: 'Request This Service',
      isVisible: true
    },
    {
      id: 'mobile',
      categoryAr: 'تطبيقات الجوال',
      categoryEn: 'iOS & Android',
      titleAr: 'تطوير تطبيقات الهواتف الذكية',
      titleEn: 'Mobile Application Development',
      descriptionAr: 'تطبيقات هواتف ذكية سلسة لنظامي iOS وأندرويد، مصممة لسرعة الأداء وتجربة استخدام مريحة ومزامنة سحابية موثوقة.',
      descriptionEn: 'Smooth, intuitive mobile apps for iOS and Android built for high user engagement, offline resilience, and seamless cloud sync.',
      highlightsAr: ['iOS وأندرويد', 'واجهات حديثة', 'مزامنة سحابية', 'عمل دون إنترنت'],
      highlightsEn: ['iOS & Android', 'Modern UI/UX', 'Cloud Sync', 'Offline Ready'],
      capabilitiesAr: [
        'تطبيقات مخصصة لنظامي Android وiOS بأداء أصيل',
        'تطبيقات للعملاء وأدوات ذكية لإدارة فرق العمل',
        'إشعارات فورية وربط آمن مع الأنظمة السحابية',
        'تحديثات مستمرة ودعم فني ومتابعة في المتاجر'
      ],
      capabilitiesEn: [
        'Native & cross-platform apps for Android and iOS',
        'Customer-facing apps & field workforce mobility tools',
        'Real-time push notifications & secure API sync',
        'Continuous store releases, monitoring & support'
      ],
      requestBtnAr: 'طلب هذه الخدمة',
      requestBtnEn: 'Request This Service',
      isVisible: true
    },
    {
      id: 'ai',
      categoryAr: 'الذكاء الاصطناعي',
      categoryEn: 'Automation & AI',
      titleAr: 'حلول الذكاء الاصطناعي',
      titleEn: 'AI Solutions',
      descriptionAr: 'دمج عملي للذكاء الاصطناعي والمساعدين الأذكياء وأتمتة العمليات لتقليل العمل اليدوي وتحويل بيانات شركتك إلى قرارات دقيقة.',
      descriptionEn: 'Practical AI integration, smart assistants, and workflow automation that eliminate manual tasks and turn company data into clear decisions.',
      highlightsAr: ['أتمتة العمليات', 'مساعدون أذكياء', 'تحليل البيانات', 'أدوات مخصصة'],
      highlightsEn: ['Workflow Automation', 'Smart Assistants', 'Data Insights', 'Custom AI Tools'],
      capabilitiesAr: [
        'دمج نماذج الذكاء الاصطناعي داخل أنظمتك الحالية',
        'روبوتات محادثة ومساعدون أذكياء لخدمة العملاء والفرق',
        'أتمتة ذكية للعمليات المتكررة لتوفير الوقت والتكلفة',
        'تحليل تنبؤي للبيانات ولوحات تقارير ذكية'
      ],
      capabilitiesEn: [
        'AI & LLM integration inside your existing systems',
        'Intelligent chatbots & domain knowledge assistants',
        'Automated workflows replacing repetitive manual work',
        'Predictive analytics & smart reporting dashboards'
      ],
      requestBtnAr: 'طلب هذه الخدمة',
      requestBtnEn: 'Request This Service',
      isVisible: true
    },
    {
      id: 'saas',
      categoryAr: 'المنصات السحابية',
      categoryEn: 'Cloud Platforms',
      titleAr: 'تطوير المنصات السحابية SaaS',
      titleEn: 'SaaS Development',
      descriptionAr: 'منصات SaaS سحابية متعددة المستأجرين بعزل تام للبيانات، وإدارة الاشتراكات والفوترة، وصلاحيات دقيقة للنمو السريع.',
      descriptionEn: 'Scalable, multi-tenant cloud SaaS products engineered with tenant data isolation, subscription billing, and role-based access control.',
      highlightsAr: ['متعددة المستأجرين', 'الاشتراكات والفوترة', 'توسع مرن', 'صلاحيات دقيقة'],
      highlightsEn: ['Multi-Tenant', 'Subscriptions & Billing', 'Elastic Scale', 'RBAC Security'],
      capabilitiesAr: [
        'معمارية متعددة المستأجرين مع عزل محكم للبيانات',
        'إدارة باقات الاشتراك والفوترة الآلية وبوابات الدفع',
        'لوحات تحكم شاملة لإدارة المستخدمين والصلاحيات',
        'بنية سحابية عالية التوافر جاهزة لاستيعاب آلاف العملاء'
      ],
      capabilitiesEn: [
        'Multi-tenant architecture with strict data isolation',
        'Automated subscription tiers, invoicing & payment gateways',
        'Executive admin dashboards & user/role permissions',
        'High-availability cloud setup ready for rapid growth'
      ],
      requestBtnAr: 'طلب هذه الخدمة',
      requestBtnEn: 'Request This Service',
      isVisible: true
    },
    {
      id: 'erp',
      categoryAr: 'أنظمة المؤسسات',
      categoryEn: 'Enterprise Systems',
      titleAr: 'أنظمة إدارة المؤسسات وتخطيط الموارد (ERP)',
      titleEn: 'ERP & Business Systems',
      descriptionAr: 'أنظمة ERP ونقاط بيع مخصصة توحّد المبيعات والمخازن والمحاسبة والموارد البشرية وإدارة الفروع في نظام مركزي واحد.',
      descriptionEn: 'Tailored ERP and POS platforms unifying sales, inventory, accounting, HR, and multi-branch operations into one central command system.',
      highlightsAr: ['نقاط البيع', 'المحاسبة', 'المخازن', 'الموارد البشرية', 'تعدد الفروع'],
      highlightsEn: ['POS & Sales', 'Accounting', 'Inventory', 'HR & Payroll', 'Multi-Branch'],
      capabilitiesAr: [
        'أنظمة كاشير ونقاط بيع (POS) سريعة للتجزئة والمطاعم',
        'محاسبة عامة متكاملة وفواتير ضريبية وتقارير أرباح',
        'إدارة المخازن المتعددة والمشتريات وحسابات الموردين',
        'شؤون الموظفين والرواتب ومزامنة الفروع لحظياً'
      ],
      capabilitiesEn: [
        'Fast POS cashier systems for retail, restaurants & wholesale',
        'Double-entry accounting, tax invoicing & financial reports',
        'Real-time multi-warehouse inventory & supplier management',
        'HR, attendance, payroll & multi-branch synchronization'
      ],
      requestBtnAr: 'طلب هذه الخدمة',
      requestBtnEn: 'Request This Service',
      isVisible: true
    }
  ],
  servicesPageShowErpModules: true,
  servicesPageErpBadgeAr: 'وحدات المنظومة المتكاملة',
  servicesPageErpBadgeEn: 'UNIFIED ERP ARCHITECTURE',
  servicesPageErpTitleAr: 'منظومة أنظمة إدارة المؤسسات والشركات (ERP) المتكاملة',
  servicesPageErpTitleEn: 'Enterprise ERP & Business Systems Suite',
  servicesPageErpSubtitleAr: 'معمارية برمجية معيارية موحدة تغطي نقاط البيع، المحاسبة العامة، المخازن، سلاسل الإمداد، وإدارة الموارد البشرية.',
  servicesPageErpSubtitleEn: 'Unified modular architecture covering point of sale, accounting, inventory, supply chain, and workforce governance.',
  servicesPageErpModules: [
    {
      code: 'POS',
      titleAr: 'نقاط البيع والكاشير',
      titleEn: 'Point of Sale (POS)',
      subtitleAr: 'كاشير المحلات والمطاعم',
      subtitleEn: 'Retail & Hospitality Cashier',
      descAr: 'قراءة سريعة للباركود، شاشات لمس، طباعة فورية، وتعدد طرق الدفع.',
      descEn: 'Fast barcode scanning, touch registers, receipt printing, and split payments.',
      isVisible: true
    },
    {
      code: 'GL',
      titleAr: 'المحاسبة والمالية',
      titleEn: 'Accounting & General Ledger',
      subtitleAr: 'القيود والميزانيات والضرائب',
      subtitleEn: 'Ledgers & Tax Reports',
      descAr: 'قيود آلية، شجرة حسابات مرنة، تقارير الأرباح والخسائر، والضرائب.',
      descEn: 'Automated journals, chart of accounts, P&L statements, and tax compliance.',
      isVisible: true
    },
    {
      code: 'IM',
      titleAr: 'المخازن والمستودعات',
      titleEn: 'Inventory & Warehousing',
      subtitleAr: 'تتبع الأصناف والفروع',
      subtitleEn: 'Multi-Warehouse Sync',
      descAr: 'أذونات صرف وإضافة، تنبيهات النواقص، تتبع الدفعات، والتحويل بين الفروع.',
      descEn: 'Stock vouchers, low-stock alerts, batch tracking, and branch transfers.',
      isVisible: true
    },
    {
      code: 'PO',
      titleAr: 'المشتريات والتوريدات',
      titleEn: 'Purchasing Management',
      subtitleAr: 'أوامر الشراء والموردين',
      subtitleEn: 'Orders & Vendor Billing',
      descAr: 'مقارنة عروض الأسعار، أوامر الشراء، استلام البضائع، وحسابات الموردين.',
      descEn: 'Vendor quotes, purchase orders, goods receipt checks, and payables.',
      isVisible: true
    },
    {
      code: 'CRM',
      titleAr: 'إدارة علاقات العملاء',
      titleEn: 'Customer Relationship (CRM)',
      subtitleAr: 'العملاء وفرص البيع',
      subtitleEn: 'Clients & Sales Pipelines',
      descAr: 'سجلات العملاء الكاملة، متابعة الصفقات، عروض الأسعار، وأرشيف التواصل.',
      descEn: 'Client history logs, sales pipelines, quotations, and follow-up archives.',
      isVisible: true
    },
    {
      code: 'HR',
      titleAr: 'الموارد البشرية والرواتب',
      titleEn: 'Human Resources & Payroll',
      subtitleAr: 'الموظفين والحضور والرواتب',
      subtitleEn: 'Workforce & Salaries',
      descAr: 'ملفات الموظفين، الحضور والانصراف، الإجازات، ومسيرات الرواتب الآلية.',
      descEn: 'Employee profiles, attendance, leave requests, and automated payroll.',
      isVisible: true
    },
    {
      code: 'TMS',
      titleAr: 'الشحن والأسطول',
      titleEn: 'Shipping & Fleet Logistics',
      subtitleAr: 'البوالص وتتبع المناديب',
      subtitleEn: 'Waybills & Delivery',
      descAr: 'إصدار البوالص، توزيع المناديب، تتبع الشحنات، وتحصيل الدفع عند الاستلام.',
      descEn: 'Waybill creation, courier dispatch, live tracking, and COD settlements.',
      isVisible: true
    },
    {
      code: 'MRP',
      titleAr: 'تخطيط وإدارة الإنتاج',
      titleEn: 'Production & Manufacturing',
      subtitleAr: 'التصنيع وخطوط الإنتاج',
      subtitleEn: 'BOM & Operations',
      descAr: 'معادلات التصنيع، استهلاك الخامات، احتساب التكلفة، وأوامر التشغيل.',
      descEn: 'Bills of materials, raw material usage, costing, and batch tracking.',
      isVisible: true
    }
  ],
  servicesPageCtaTitleAr: 'جاهز لتحويل فكرتك إلى منتج رقمي؟',
  servicesPageCtaTitleEn: 'Ready to Turn Your Idea into a Digital Product?',
  servicesPageCtaSubtitleAr: 'احكي لنا تفاصيل مشروعك وفريقنا سيتواصل معك بخطة تنفيذ وتقدير زمني واضح خلال 24 ساعة.',
  servicesPageCtaSubtitleEn: 'Tell us about your project and our team will reply with a clear roadmap and estimate within 24 hours.',
  servicesPageCtaBtnAr: 'ابدأ مشروعك الآن',
  servicesPageCtaBtnEn: 'Start Your Project',

  // /projects page defaults
  projectsPageTagAr: 'دراسات الحالة والمشاريع المنجزة',
  projectsPageTagEn: 'Case Studies & Deliveries',
  projectsPageTitleAr: 'معرض المشاريع والأنظمة المنفذة',
  projectsPageTitleEn: 'Engineered Software Portfolio',
  projectsPageSubtitleAr: 'استكشف أحدث مشاريعنا المطبقة في بيئات الإنتاج الحقيقية عبر تطبيقات الويب، وأنظمة ERP، والمنصات السحابية، والذكاء الاصطناعي.',
  projectsPageSubtitleEn: 'Explore our recent production deliveries across web applications, enterprise ERPs, cloud SaaS, and AI systems.',
  projectsPageFilterAllAr: 'كافة المشاريع',
  projectsPageFilterAllEn: 'All Projects',
  projectsPageFilterWebAr: 'تطبيقات الويب',
  projectsPageFilterWebEn: 'Web Applications',
  projectsPageFilterMobileAr: 'تطبيقات الهواتف',
  projectsPageFilterMobileEn: 'Mobile Apps',
  projectsPageFilterAiAr: 'حلول الذكاء الاصطناعي',
  projectsPageFilterAiEn: 'AI Solutions',
  projectsPageFilterSaasAr: 'منصات SaaS',
  projectsPageFilterSaasEn: 'SaaS Platforms',
  projectsPageFilterErpAr: 'أنظمة ERP والأعمال',
  projectsPageFilterErpEn: 'ERP & Business',
  projectsPageViewBtnAr: 'تفاصيل المشروع',
  projectsPageViewBtnEn: 'View Project',
  projectsPageEmptyTitleAr: 'لم يتم العثور على مشاريع',
  projectsPageEmptyTitleEn: 'No Projects Found',
  projectsPageEmptyDescAr: 'لا توجد مشاريع منشورة حالياً تحت هذا التصنيف.',
  projectsPageEmptyDescEn: 'No projects are currently published under this category.',

  // /clients page defaults
  clientsPageTagAr: 'شركاء النجاح',
  clientsPageTagEn: 'Trusted Partners',
  clientsPageTitleAr: 'عملاؤنا',
  clientsPageTitleEn: 'Our Clients',
  clientsPageSubtitleAr: 'نخبة من الشركات والمؤسسات التي تشرّفنا بالعمل معها وبناء حلولها الرقمية.',
  clientsPageSubtitleEn: 'Organizations and businesses we are proud to build digital solutions with.',
  clientsPageEmptyTitleAr: 'قائمة العملاء قيد التحديث',
  clientsPageEmptyTitleEn: 'No Clients Listed Yet',
  clientsPageEmptyDescAr: 'سيتم إضافة شعارات وبيانات عملائنا هنا قريباً.',
  clientsPageEmptyDescEn: 'Our client showcase will appear here soon.',
  clientsPageVisitBtnAr: 'زيارة الموقع',
  clientsPageVisitBtnEn: 'Visit Website',

  // /founders page defaults
  foundersPageTagAr: 'قيادة إنفوكس',
  foundersPageTagEn: 'INVOX Leadership',
  foundersPageTitleAr: 'المؤسسون',
  foundersPageTitleEn: 'Our Founders',
  foundersPageSubtitleAr: 'تعرّف على الفريق المؤسس لشركة إنفوكس، خلفياتنا الأكاديمية، أعمالنا السابقة، وطرق التواصل المباشر معنا.',
  foundersPageSubtitleEn: 'Meet the founding team behind INVOX, our academic backgrounds, personal portfolios, and direct contact channels.',
  foundersPageEmptyTitleAr: 'صفحة المؤسسين قيد التحديث',
  foundersPageEmptyTitleEn: 'Founders Profiles Coming Soon',
  foundersPageEmptyDescAr: 'سيتم إضافة صور وبيانات المؤسسين قريباً من لوحة التحكم.',
  foundersPageEmptyDescEn: 'Our founders profiles and portfolios will appear here soon.',
  foundersPageEducationLabelAr: 'التعليم',
  foundersPageEducationLabelEn: 'Education',
  foundersPagePortfolioBtnAr: 'عرض البورتفوليو',
  foundersPagePortfolioBtnEn: 'View Portfolio',

  // /contact page defaults
  contactPageTagAr: 'قنوات التواصل المباشر',
  contactPageTagEn: 'Direct Communication',
  contactPageTitleAr: 'تواصل مباشرة مع فريقنا الهندسي',
  contactPageTitleEn: 'Get in Touch with Our Engineering Team',
  contactPageSubtitleAr: 'سواء كنت تواجه تحدياً تقنياً محدداً أو ترغب في مناقشة مخطط معماري لمشروعك، فريقنا جاهز لمساعدتك.',
  contactPageSubtitleEn: 'Whether you have a specific software challenge or wish to explore an architectural blueprint, our partners are ready to assist.',
  contactPageChannelsTitleAr: 'قنوات الاتصال المباشرة',
  contactPageChannelsTitleEn: 'Direct Engineering Channels',
  contactPageChannelsDescAr: 'تتم مراجعة جميع الاستفسارات والطلبات مباشرة من قِبل مهندسينا المؤسسين خلال 24 ساعة عمل.',
  contactPageChannelsDescEn: 'All inquiries are reviewed directly by our founding software architects within 24 business hours.',
  contactPageConsultBadgeAr: 'المكتب الهندسي المباشر',
  contactPageConsultBadgeEn: 'Direct Founder Desk',
  contactPageConsultTitleAr: 'استشارة هندسية وتقنية مجانية',
  contactPageConsultTitleEn: 'Free Technical Consultation',
  contactPageConsultDescAr: 'تحدث مباشرة مع القيادة التقنية للشركة. تواصل عبر واتساب لمحادثة فورية أو راسلنا عبر البريد الإلكتروني.',
  contactPageConsultDescEn: 'Discuss your project directly with our technical founders. Choose WhatsApp for instant technical chat or email for detailed project scopes.',
  contactPageBuilderBadgeAr: 'المسار الموصى به',
  contactPageBuilderBadgeEn: 'Recommended',
  contactPageBuilderTitleAr: 'هل لديك متطلبات مفصلة لمشروعك؟',
  contactPageBuilderTitleEn: 'Need Detailed Scoping?',
  contactPageBuilderDescAr: 'استخدم نموذج طلب المشروع التفاعلي لاختيار الخدمة المطلوبة وتحديد متطلباتك التقنية والحصول على خطة تنفيذية خلال 24 ساعة.',
  contactPageBuilderDescEn: 'Use our Interactive Project Request Builder to choose your service, outline your technical requirements, and receive an architectural roadmap within 24 hours.',
  contactPageBuilderBtnAr: 'فتح منشئ المشاريع التفاعلي',
  contactPageBuilderBtnEn: 'Open Project Builder',
  contactPageFormTitleAr: 'أرسل استفسارك الرسمي',
  contactPageFormTitleEn: 'Send an Official Message',
  contactPageFormDescAr: 'يرجى ملء النموذج أدناه وسيقوم فريقنا الهندسي بالرد عليك بملاحظات معمارية دقيقة.',
  contactPageFormDescEn: 'Fill out the form below and our team will get back to you with architectural feedback.',
  contactPageFormBtnAr: 'إرسال الاستفسار',
  contactPageFormBtnEn: 'Submit Inquiry'
};

export function cloneDefaultHomeSections(): HomeSectionsContent {
  return JSON.parse(JSON.stringify(DEFAULT_HOME_SECTIONS)) as HomeSectionsContent;
}

export function parseHomeSectionsJson(raw?: string | null): HomeSectionsContent {
  const base = cloneDefaultHomeSections();
  if (!raw || !raw.trim()) {
    return base;
  }

  try {
    const parsed = JSON.parse(raw) as Partial<HomeSectionsContent>;
    if (!parsed || typeof parsed !== 'object') {
      return base;
    }

    return {
      servicesCards: Array.isArray(parsed.servicesCards) && parsed.servicesCards.length > 0
        ? parsed.servicesCards.map((c, idx) => {
            const fallback = base.servicesCards.find(b => b.id === c.id) ?? base.servicesCards[idx] ?? base.servicesCards[0];
            return {
              ...fallback,
              ...c,
              isVisible: c.isVisible !== false
            };
          })
        : base.servicesCards,
      servicesCustomCtaAr: parsed.servicesCustomCtaAr?.trim() || base.servicesCustomCtaAr,
      servicesCustomCtaEn: parsed.servicesCustomCtaEn?.trim() || base.servicesCustomCtaEn,
      servicesCustomBtnAr: parsed.servicesCustomBtnAr?.trim() || base.servicesCustomBtnAr,
      servicesCustomBtnEn: parsed.servicesCustomBtnEn?.trim() || base.servicesCustomBtnEn,

      methodologyStages: Array.isArray(parsed.methodologyStages) && parsed.methodologyStages.length > 0
        ? parsed.methodologyStages.map((s, idx) => ({
            ...base.methodologyStages[idx] ?? base.methodologyStages[0],
            ...s
          }))
        : base.methodologyStages,

      aboutAssurancesHeadingAr: parsed.aboutAssurancesHeadingAr?.trim() || base.aboutAssurancesHeadingAr,
      aboutAssurancesHeadingEn: parsed.aboutAssurancesHeadingEn?.trim() || base.aboutAssurancesHeadingEn,
      aboutAssurances: Array.isArray(parsed.aboutAssurances) && parsed.aboutAssurances.length > 0
        ? parsed.aboutAssurances
        : base.aboutAssurances,
      aboutPillars: Array.isArray(parsed.aboutPillars) && parsed.aboutPillars.length > 0
        ? parsed.aboutPillars
        : base.aboutPillars,

      partnersTitleAr: parsed.partnersTitleAr?.trim() || base.partnersTitleAr,
      partnersTitleHighlightAr: parsed.partnersTitleHighlightAr !== undefined
        ? (parsed.partnersTitleHighlightAr ?? '').trim()
        : base.partnersTitleHighlightAr,
      partnersTitleEn: parsed.partnersTitleEn?.trim() || base.partnersTitleEn,
      partnersTitleHighlightEn: parsed.partnersTitleHighlightEn !== undefined
        ? (parsed.partnersTitleHighlightEn ?? '').trim()
        : base.partnersTitleHighlightEn,
      partnersSubtitleAr: parsed.partnersSubtitleAr?.trim() || base.partnersSubtitleAr,
      partnersSubtitleEn: parsed.partnersSubtitleEn?.trim() || base.partnersSubtitleEn,

      ctaMicrocopyAr: parsed.ctaMicrocopyAr?.trim() || base.ctaMicrocopyAr,
      ctaMicrocopyEn: parsed.ctaMicrocopyEn?.trim() || base.ctaMicrocopyEn,

      heroMicrocopyAr: parsed.heroMicrocopyAr?.trim() || base.heroMicrocopyAr,
      heroMicrocopyEn: parsed.heroMicrocopyEn?.trim() || base.heroMicrocopyEn,

      servicesPageTagAr: parsed.servicesPageTagAr?.trim() || base.servicesPageTagAr,
      servicesPageTagEn: parsed.servicesPageTagEn?.trim() || base.servicesPageTagEn,
      servicesPageTitleAr: parsed.servicesPageTitleAr?.trim() || base.servicesPageTitleAr,
      servicesPageTitleEn: parsed.servicesPageTitleEn?.trim() || base.servicesPageTitleEn,
      servicesPageSubtitleAr: parsed.servicesPageSubtitleAr?.trim() || base.servicesPageSubtitleAr,
      servicesPageSubtitleEn: parsed.servicesPageSubtitleEn?.trim() || base.servicesPageSubtitleEn,
      servicesPageItems: Array.isArray(parsed.servicesPageItems) && parsed.servicesPageItems.length > 0
        ? parsed.servicesPageItems.map((item, idx) => {
            const fallback = base.servicesPageItems.find(b => b.id === item.id) ?? base.servicesPageItems[idx] ?? base.servicesPageItems[0];
            return {
              ...fallback,
              ...item,
              highlightsAr: Array.isArray(item.highlightsAr) ? item.highlightsAr : fallback.highlightsAr,
              highlightsEn: Array.isArray(item.highlightsEn) ? item.highlightsEn : fallback.highlightsEn,
              capabilitiesAr: Array.isArray(item.capabilitiesAr) ? item.capabilitiesAr : fallback.capabilitiesAr,
              capabilitiesEn: Array.isArray(item.capabilitiesEn) ? item.capabilitiesEn : fallback.capabilitiesEn,
              isVisible: item.isVisible !== false
            };
          })
        : base.servicesPageItems,
      servicesPageShowErpModules: parsed.servicesPageShowErpModules !== false,
      servicesPageErpBadgeAr: parsed.servicesPageErpBadgeAr?.trim() || base.servicesPageErpBadgeAr,
      servicesPageErpBadgeEn: parsed.servicesPageErpBadgeEn?.trim() || base.servicesPageErpBadgeEn,
      servicesPageErpTitleAr: parsed.servicesPageErpTitleAr?.trim() || base.servicesPageErpTitleAr,
      servicesPageErpTitleEn: parsed.servicesPageErpTitleEn?.trim() || base.servicesPageErpTitleEn,
      servicesPageErpSubtitleAr: parsed.servicesPageErpSubtitleAr?.trim() || base.servicesPageErpSubtitleAr,
      servicesPageErpSubtitleEn: parsed.servicesPageErpSubtitleEn?.trim() || base.servicesPageErpSubtitleEn,
      servicesPageErpModules: Array.isArray(parsed.servicesPageErpModules) && parsed.servicesPageErpModules.length > 0
        ? parsed.servicesPageErpModules.map((mod, idx) => {
            const fallback = base.servicesPageErpModules.find(b => b.code === mod.code) ?? base.servicesPageErpModules[idx] ?? base.servicesPageErpModules[0];
            return {
              ...fallback,
              ...mod,
              isVisible: mod.isVisible !== false
            };
          })
        : base.servicesPageErpModules,
      servicesPageCtaTitleAr: parsed.servicesPageCtaTitleAr?.trim() || base.servicesPageCtaTitleAr,
      servicesPageCtaTitleEn: parsed.servicesPageCtaTitleEn?.trim() || base.servicesPageCtaTitleEn,
      servicesPageCtaSubtitleAr: parsed.servicesPageCtaSubtitleAr?.trim() || base.servicesPageCtaSubtitleAr,
      servicesPageCtaSubtitleEn: parsed.servicesPageCtaSubtitleEn?.trim() || base.servicesPageCtaSubtitleEn,
      servicesPageCtaBtnAr: parsed.servicesPageCtaBtnAr?.trim() || base.servicesPageCtaBtnAr,
      servicesPageCtaBtnEn: parsed.servicesPageCtaBtnEn?.trim() || base.servicesPageCtaBtnEn,

      projectsPageTagAr: parsed.projectsPageTagAr?.trim() || base.projectsPageTagAr,
      projectsPageTagEn: parsed.projectsPageTagEn?.trim() || base.projectsPageTagEn,
      projectsPageTitleAr: parsed.projectsPageTitleAr?.trim() || base.projectsPageTitleAr,
      projectsPageTitleEn: parsed.projectsPageTitleEn?.trim() || base.projectsPageTitleEn,
      projectsPageSubtitleAr: parsed.projectsPageSubtitleAr?.trim() || base.projectsPageSubtitleAr,
      projectsPageSubtitleEn: parsed.projectsPageSubtitleEn?.trim() || base.projectsPageSubtitleEn,
      projectsPageFilterAllAr: parsed.projectsPageFilterAllAr?.trim() || base.projectsPageFilterAllAr,
      projectsPageFilterAllEn: parsed.projectsPageFilterAllEn?.trim() || base.projectsPageFilterAllEn,
      projectsPageFilterWebAr: parsed.projectsPageFilterWebAr?.trim() || base.projectsPageFilterWebAr,
      projectsPageFilterWebEn: parsed.projectsPageFilterWebEn?.trim() || base.projectsPageFilterWebEn,
      projectsPageFilterMobileAr: parsed.projectsPageFilterMobileAr?.trim() || base.projectsPageFilterMobileAr,
      projectsPageFilterMobileEn: parsed.projectsPageFilterMobileEn?.trim() || base.projectsPageFilterMobileEn,
      projectsPageFilterAiAr: parsed.projectsPageFilterAiAr?.trim() || base.projectsPageFilterAiAr,
      projectsPageFilterAiEn: parsed.projectsPageFilterAiEn?.trim() || base.projectsPageFilterAiEn,
      projectsPageFilterSaasAr: parsed.projectsPageFilterSaasAr?.trim() || base.projectsPageFilterSaasAr,
      projectsPageFilterSaasEn: parsed.projectsPageFilterSaasEn?.trim() || base.projectsPageFilterSaasEn,
      projectsPageFilterErpAr: parsed.projectsPageFilterErpAr?.trim() || base.projectsPageFilterErpAr,
      projectsPageFilterErpEn: parsed.projectsPageFilterErpEn?.trim() || base.projectsPageFilterErpEn,
      projectsPageViewBtnAr: parsed.projectsPageViewBtnAr?.trim() || base.projectsPageViewBtnAr,
      projectsPageViewBtnEn: parsed.projectsPageViewBtnEn?.trim() || base.projectsPageViewBtnEn,
      projectsPageEmptyTitleAr: parsed.projectsPageEmptyTitleAr?.trim() || base.projectsPageEmptyTitleAr,
      projectsPageEmptyTitleEn: parsed.projectsPageEmptyTitleEn?.trim() || base.projectsPageEmptyTitleEn,
      projectsPageEmptyDescAr: parsed.projectsPageEmptyDescAr?.trim() || base.projectsPageEmptyDescAr,
      projectsPageEmptyDescEn: parsed.projectsPageEmptyDescEn?.trim() || base.projectsPageEmptyDescEn,

      clientsPageTagAr: parsed.clientsPageTagAr?.trim() || base.clientsPageTagAr,
      clientsPageTagEn: parsed.clientsPageTagEn?.trim() || base.clientsPageTagEn,
      clientsPageTitleAr: parsed.clientsPageTitleAr?.trim() || base.clientsPageTitleAr,
      clientsPageTitleEn: parsed.clientsPageTitleEn?.trim() || base.clientsPageTitleEn,
      clientsPageSubtitleAr: parsed.clientsPageSubtitleAr?.trim() || base.clientsPageSubtitleAr,
      clientsPageSubtitleEn: parsed.clientsPageSubtitleEn?.trim() || base.clientsPageSubtitleEn,
      clientsPageEmptyTitleAr: parsed.clientsPageEmptyTitleAr?.trim() || base.clientsPageEmptyTitleAr,
      clientsPageEmptyTitleEn: parsed.clientsPageEmptyTitleEn?.trim() || base.clientsPageEmptyTitleEn,
      clientsPageEmptyDescAr: parsed.clientsPageEmptyDescAr?.trim() || base.clientsPageEmptyDescAr,
      clientsPageEmptyDescEn: parsed.clientsPageEmptyDescEn?.trim() || base.clientsPageEmptyDescEn,
      clientsPageVisitBtnAr: parsed.clientsPageVisitBtnAr?.trim() || base.clientsPageVisitBtnAr,
      clientsPageVisitBtnEn: parsed.clientsPageVisitBtnEn?.trim() || base.clientsPageVisitBtnEn,

      foundersPageTagAr: parsed.foundersPageTagAr?.trim() || base.foundersPageTagAr,
      foundersPageTagEn: parsed.foundersPageTagEn?.trim() || base.foundersPageTagEn,
      foundersPageTitleAr: parsed.foundersPageTitleAr?.trim() || base.foundersPageTitleAr,
      foundersPageTitleEn: parsed.foundersPageTitleEn?.trim() || base.foundersPageTitleEn,
      foundersPageSubtitleAr: parsed.foundersPageSubtitleAr?.trim() || base.foundersPageSubtitleAr,
      foundersPageSubtitleEn: parsed.foundersPageSubtitleEn?.trim() || base.foundersPageSubtitleEn,
      foundersPageEmptyTitleAr: parsed.foundersPageEmptyTitleAr?.trim() || base.foundersPageEmptyTitleAr,
      foundersPageEmptyTitleEn: parsed.foundersPageEmptyTitleEn?.trim() || base.foundersPageEmptyTitleEn,
      foundersPageEmptyDescAr: parsed.foundersPageEmptyDescAr?.trim() || base.foundersPageEmptyDescAr,
      foundersPageEmptyDescEn: parsed.foundersPageEmptyDescEn?.trim() || base.foundersPageEmptyDescEn,
      foundersPageEducationLabelAr: parsed.foundersPageEducationLabelAr?.trim() || base.foundersPageEducationLabelAr,
      foundersPageEducationLabelEn: parsed.foundersPageEducationLabelEn?.trim() || base.foundersPageEducationLabelEn,
      foundersPagePortfolioBtnAr: parsed.foundersPagePortfolioBtnAr?.trim() || base.foundersPagePortfolioBtnAr,
      foundersPagePortfolioBtnEn: parsed.foundersPagePortfolioBtnEn?.trim() || base.foundersPagePortfolioBtnEn,

      contactPageTagAr: parsed.contactPageTagAr?.trim() || base.contactPageTagAr,
      contactPageTagEn: parsed.contactPageTagEn?.trim() || base.contactPageTagEn,
      contactPageTitleAr: parsed.contactPageTitleAr?.trim() || base.contactPageTitleAr,
      contactPageTitleEn: parsed.contactPageTitleEn?.trim() || base.contactPageTitleEn,
      contactPageSubtitleAr: parsed.contactPageSubtitleAr?.trim() || base.contactPageSubtitleAr,
      contactPageSubtitleEn: parsed.contactPageSubtitleEn?.trim() || base.contactPageSubtitleEn,
      contactPageChannelsTitleAr: parsed.contactPageChannelsTitleAr?.trim() || base.contactPageChannelsTitleAr,
      contactPageChannelsTitleEn: parsed.contactPageChannelsTitleEn?.trim() || base.contactPageChannelsTitleEn,
      contactPageChannelsDescAr: parsed.contactPageChannelsDescAr?.trim() || base.contactPageChannelsDescAr,
      contactPageChannelsDescEn: parsed.contactPageChannelsDescEn?.trim() || base.contactPageChannelsDescEn,
      contactPageConsultBadgeAr: parsed.contactPageConsultBadgeAr?.trim() || base.contactPageConsultBadgeAr,
      contactPageConsultBadgeEn: parsed.contactPageConsultBadgeEn?.trim() || base.contactPageConsultBadgeEn,
      contactPageConsultTitleAr: parsed.contactPageConsultTitleAr?.trim() || base.contactPageConsultTitleAr,
      contactPageConsultTitleEn: parsed.contactPageConsultTitleEn?.trim() || base.contactPageConsultTitleEn,
      contactPageConsultDescAr: parsed.contactPageConsultDescAr?.trim() || base.contactPageConsultDescAr,
      contactPageConsultDescEn: parsed.contactPageConsultDescEn?.trim() || base.contactPageConsultDescEn,
      contactPageBuilderBadgeAr: parsed.contactPageBuilderBadgeAr?.trim() || base.contactPageBuilderBadgeAr,
      contactPageBuilderBadgeEn: parsed.contactPageBuilderBadgeEn?.trim() || base.contactPageBuilderBadgeEn,
      contactPageBuilderTitleAr: parsed.contactPageBuilderTitleAr?.trim() || base.contactPageBuilderTitleAr,
      contactPageBuilderTitleEn: parsed.contactPageBuilderTitleEn?.trim() || base.contactPageBuilderTitleEn,
      contactPageBuilderDescAr: parsed.contactPageBuilderDescAr?.trim() || base.contactPageBuilderDescAr,
      contactPageBuilderDescEn: parsed.contactPageBuilderDescEn?.trim() || base.contactPageBuilderDescEn,
      contactPageBuilderBtnAr: parsed.contactPageBuilderBtnAr?.trim() || base.contactPageBuilderBtnAr,
      contactPageBuilderBtnEn: parsed.contactPageBuilderBtnEn?.trim() || base.contactPageBuilderBtnEn,
      contactPageFormTitleAr: parsed.contactPageFormTitleAr?.trim() || base.contactPageFormTitleAr,
      contactPageFormTitleEn: parsed.contactPageFormTitleEn?.trim() || base.contactPageFormTitleEn,
      contactPageFormDescAr: parsed.contactPageFormDescAr?.trim() || base.contactPageFormDescAr,
      contactPageFormDescEn: parsed.contactPageFormDescEn?.trim() || base.contactPageFormDescEn,
      contactPageFormBtnAr: parsed.contactPageFormBtnAr?.trim() || base.contactPageFormBtnAr,
      contactPageFormBtnEn: parsed.contactPageFormBtnEn?.trim() || base.contactPageFormBtnEn
    };
  } catch {
    return base;
  }
}
