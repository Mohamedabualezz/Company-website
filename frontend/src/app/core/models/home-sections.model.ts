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
      actionLabelEn: 'Explore Service'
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
      actionLabelEn: 'Explore Service'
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
      actionLabelEn: 'Explore Service'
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
      actionLabelEn: 'Explore Service'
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
      actionLabelEn: 'Explore Service'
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
  heroMicrocopyEn: 'Free consultation • Reply within 24 hours • No commitment'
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
        ? parsed.servicesCards.map((c, idx) => ({
            ...base.servicesCards[idx] ?? base.servicesCards[0],
            ...c
          }))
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
      heroMicrocopyEn: parsed.heroMicrocopyEn?.trim() || base.heroMicrocopyEn
    };
  } catch {
    return base;
  }
}
