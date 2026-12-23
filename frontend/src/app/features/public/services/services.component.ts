import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { LocalizationService } from '../../../core/services/localization.service';
import { ServiceArtworkComponent } from '../../../shared/components/service-artwork/service-artwork.component';

export interface ServiceDetailItem {
  id: string;
  backendSlug: string;
  categoryEn: string;
  categoryAr: string;
  titleEn: string;
  titleAr: string;
  descriptionEn: string;
  descriptionAr: string;
  image: string;
  highlightsEn: string[];
  highlightsAr: string[];
  capabilitiesEn: string[];
  capabilitiesAr: string[];
}

export interface ErpModuleItem {
  code: string;
  titleEn: string;
  titleAr: string;
  subtitleEn: string;
  subtitleAr: string;
  descEn: string;
  descAr: string;
}

@Component({
  selector: 'app-services',
  standalone: true,
  imports: [CommonModule, RouterLink, ServiceArtworkComponent],
  templateUrl: './services.component.html',
  styleUrl: './services.component.scss'
})
export class ServicesComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  readonly loc = inject(LocalizationService);

  readonly selectedService = signal<string>('web');

  readonly servicesList: ServiceDetailItem[] = [
    {
      id: 'web',
      backendSlug: 'corporate-website',
      categoryEn: 'Web Engineering',
      categoryAr: 'تطوير الويب',
      titleEn: 'Web Development',
      titleAr: 'تطوير تطبيقات ومواقع الويب',
      descriptionEn: 'Fast, secure, and SEO-ready web platforms—from corporate sites and landing pages to full-scale e-commerce and custom web apps.',
      descriptionAr: 'مواقع وتطبيقات ويب سريعة وآمنة ومتوافقة مع محركات البحث، بدءاً من مواقع الشركات وصفحات الهبوط وحتى المتاجر والمنصات المتكاملة.',
      image: '/assets/images/services/web.webp',
      highlightsEn: ['High Performance', 'Advanced Security', 'Responsive UI', 'SEO Ready'],
      highlightsAr: ['أداء فائق', 'حماية متقدمة', 'تصميم متجاوب', 'متوافق مع SEO'],
      capabilitiesEn: [
        'Custom corporate websites, landing pages & web portals',
        'High-conversion e-commerce & payment integrations',
        'Sub-second performance & mobile-first responsiveness',
        'Multi-layer security, SSL & maintainable architecture'
      ],
      capabilitiesAr: [
        'مواقع الشركات وصفحات الهبوط والبوابات الإلكترونية',
        'متاجر إلكترونية متكاملة مع بوابات الدفع',
        'سرعة تحميل فائقة وتجاوب كامل مع كل الشاشات',
        'حماية متعددة الطبقات وبنية برمجية قابلة للتوسع'
      ]
    },
    {
      id: 'mobile',
      backendSlug: 'mobile-app',
      categoryEn: 'iOS & Android',
      categoryAr: 'تطبيقات الجوال',
      titleEn: 'Mobile Application Development',
      titleAr: 'تطوير تطبيقات الهواتف الذكية',
      descriptionEn: 'Smooth, intuitive mobile apps for iOS and Android built for high user engagement, offline resilience, and seamless cloud sync.',
      descriptionAr: 'تطبيقات هواتف ذكية سلسة لنظامي iOS وأندرويد، مصممة لسرعة الأداء وتجربة استخدام مريحة ومزامنة سحابية موثوقة.',
      image: '/assets/images/services/mobile-app.webp',
      highlightsEn: ['iOS & Android', 'Modern UI/UX', 'Cloud Sync', 'Offline Ready'],
      highlightsAr: ['iOS وأندرويد', 'واجهات حديثة', 'مزامنة سحابية', 'عمل دون إنترنت'],
      capabilitiesEn: [
        'Native & cross-platform apps for Android and iOS',
        'Customer-facing apps & field workforce mobility tools',
        'Real-time push notifications & secure API sync',
        'Continuous store releases, monitoring & support'
      ],
      capabilitiesAr: [
        'تطبيقات مخصصة لنظامي Android وiOS بأداء أصيل',
        'تطبيقات للعملاء وأدوات ذكية لإدارة فرق العمل',
        'إشعارات فورية وربط آمن مع الأنظمة السحابية',
        'تحديثات مستمرة ودعم فني ومتابعة في المتاجر'
      ]
    },
    {
      id: 'ai',
      backendSlug: 'custom-software',
      categoryEn: 'Automation & AI',
      categoryAr: 'الذكاء الاصطناعي',
      titleEn: 'AI Solutions',
      titleAr: 'حلول الذكاء الاصطناعي',
      descriptionEn: 'Practical AI integration, smart assistants, and workflow automation that eliminate manual tasks and turn company data into clear decisions.',
      descriptionAr: 'دمج عملي للذكاء الاصطناعي والمساعدين الأذكياء وأتمتة العمليات لتقليل العمل اليدوي وتحويل بيانات شركتك إلى قرارات دقيقة.',
      image: '/assets/images/services/ai-solution.webp',
      highlightsEn: ['Workflow Automation', 'Smart Assistants', 'Data Insights', 'Custom AI Tools'],
      highlightsAr: ['أتمتة العمليات', 'مساعدون أذكياء', 'تحليل البيانات', 'أدوات مخصصة'],
      capabilitiesEn: [
        'AI & LLM integration inside your existing systems',
        'Intelligent chatbots & domain knowledge assistants',
        'Automated workflows replacing repetitive manual work',
        'Predictive analytics & smart reporting dashboards'
      ],
      capabilitiesAr: [
        'دمج نماذج الذكاء الاصطناعي داخل أنظمتك الحالية',
        'روبوتات محادثة ومساعدون أذكياء لخدمة العملاء والفرق',
        'أتمتة ذكية للعمليات المتكررة لتوفير الوقت والتكلفة',
        'تحليل تنبؤي للبيانات ولوحات تقارير ذكية'
      ]
    },
    {
      id: 'saas',
      backendSlug: 'saas-platform',
      categoryEn: 'Cloud Platforms',
      categoryAr: 'المنصات السحابية',
      titleEn: 'SaaS Development',
      titleAr: 'تطوير المنصات السحابية SaaS',
      descriptionEn: 'Scalable, multi-tenant cloud SaaS products engineered with tenant data isolation, subscription billing, and role-based access control.',
      descriptionAr: 'منصات SaaS سحابية متعددة المستأجرين بعزل تام للبيانات، وإدارة الاشتراكات والفوترة، وصلاحيات دقيقة للنمو السريع.',
      image: '/assets/images/services/saas.webp',
      highlightsEn: ['Multi-Tenant', 'Subscriptions & Billing', 'Elastic Scale', 'RBAC Security'],
      highlightsAr: ['متعددة المستأجرين', 'الاشتراكات والفوترة', 'توسع مرن', 'صلاحيات دقيقة'],
      capabilitiesEn: [
        'Multi-tenant architecture with strict data isolation',
        'Automated subscription tiers, invoicing & payment gateways',
        'Executive admin dashboards & user/role permissions',
        'High-availability cloud setup ready for rapid growth'
      ],
      capabilitiesAr: [
        'معمارية متعددة المستأجرين مع عزل محكم للبيانات',
        'إدارة باقات الاشتراك والفوترة الآلية وبوابات الدفع',
        'لوحات تحكم شاملة لإدارة المستخدمين والصلاحيات',
        'بنية سحابية عالية التوافر جاهزة لاستيعاب آلاف العملاء'
      ]
    },
    {
      id: 'erp',
      backendSlug: 'erp-system',
      categoryEn: 'Enterprise Systems',
      categoryAr: 'أنظمة المؤسسات',
      titleEn: 'ERP & Business Systems',
      titleAr: 'أنظمة إدارة المؤسسات وتخطيط الموارد (ERP)',
      descriptionEn: 'Tailored ERP and POS platforms unifying sales, inventory, accounting, HR, and multi-branch operations into one central command system.',
      descriptionAr: 'أنظمة ERP ونقاط بيع مخصصة توحّد المبيعات والمخازن والمحاسبة والموارد البشرية وإدارة الفروع في نظام مركزي واحد.',
      image: '/assets/images/services/erp.webp',
      highlightsEn: ['POS & Sales', 'Accounting', 'Inventory', 'HR & Payroll', 'Multi-Branch'],
      highlightsAr: ['نقاط البيع', 'المحاسبة', 'المخازن', 'الموارد البشرية', 'تعدد الفروع'],
      capabilitiesEn: [
        'Fast POS cashier systems for retail, restaurants & wholesale',
        'Double-entry accounting, tax invoicing & financial reports',
        'Real-time multi-warehouse inventory & supplier management',
        'HR, attendance, payroll & multi-branch synchronization'
      ],
      capabilitiesAr: [
        'أنظمة كاشير ونقاط بيع (POS) سريعة للتجزئة والمطاعم',
        'محاسبة عامة متكاملة وفواتير ضريبية وتقارير أرباح',
        'إدارة المخازن المتعددة والمشتريات وحسابات الموردين',
        'شؤون الموظفين والرواتب ومزامنة الفروع لحظياً'
      ]
    }
  ];

  // 8 Enterprise ERP Modules
  readonly erpModules: ErpModuleItem[] = [
    {
      code: 'POS',
      titleEn: 'Point of Sale (POS)',
      titleAr: 'نقاط البيع والكاشير',
      subtitleEn: 'Retail & Hospitality Cashier',
      subtitleAr: 'كاشير المحلات والمطاعم',
      descEn: 'Fast barcode scanning, touch registers, receipt printing, and split payments.',
      descAr: 'قراءة سريعة للباركود، شاشات لمس، طباعة فورية، وتعدد طرق الدفع.'
    },
    {
      code: 'GL',
      titleEn: 'Accounting & General Ledger',
      titleAr: 'المحاسبة والمالية',
      subtitleEn: 'Ledgers & Tax Reports',
      subtitleAr: 'القيود والميزانيات والضرائب',
      descEn: 'Automated journals, chart of accounts, P&L statements, and tax compliance.',
      descAr: 'قيود آلية، شجرة حسابات مرنة، تقارير الأرباح والخسائر، والضرائب.'
    },
    {
      code: 'IM',
      titleEn: 'Inventory & Warehousing',
      titleAr: 'المخازن والمستودعات',
      subtitleEn: 'Multi-Warehouse Sync',
      subtitleAr: 'تتبع الأصناف والفروع',
      descEn: 'Stock vouchers, low-stock alerts, batch tracking, and branch transfers.',
      descAr: 'أذونات صرف وإضافة، تنبيهات النواقص، تتبع الدفعات، والتحويل بين الفروع.'
    },
    {
      code: 'PO',
      titleEn: 'Purchasing Management',
      titleAr: 'المشتريات والتوريدات',
      subtitleEn: 'Orders & Vendor Billing',
      subtitleAr: 'أوامر الشراء والموردين',
      descEn: 'Vendor quotes, purchase orders, goods receipt checks, and payables.',
      descAr: 'مقارنة عروض الأسعار، أوامر الشراء، استلام البضائع، وحسابات الموردين.'
    },
    {
      code: 'CRM',
      titleEn: 'Customer Relationship (CRM)',
      titleAr: 'إدارة علاقات العملاء',
      subtitleEn: 'Clients & Sales Pipelines',
      subtitleAr: 'العملاء وفرص البيع',
      descEn: 'Client history logs, sales pipelines, quotations, and follow-up archives.',
      descAr: 'سجلات العملاء الكاملة، متابعة الصفقات، عروض الأسعار، وأرشيف التواصل.'
    },
    {
      code: 'HR',
      titleEn: 'Human Resources & Payroll',
      titleAr: 'الموارد البشرية والرواتب',
      subtitleEn: 'Workforce & Salaries',
      subtitleAr: 'الموظفين والحضور والرواتب',
      descEn: 'Employee profiles, attendance, leave requests, and automated payroll.',
      descAr: 'ملفات الموظفين، الحضور والانصراف، الإجازات، ومسيرات الرواتب الآلية.'
    },
    {
      code: 'TMS',
      titleEn: 'Shipping & Fleet Logistics',
      titleAr: 'الشحن والأسطول',
      subtitleEn: 'Waybills & Delivery',
      subtitleAr: 'البوالص وتتبع المناديب',
      descEn: 'Waybill creation, courier dispatch, live tracking, and COD settlements.',
      descAr: 'إصدار البوالص، توزيع المناديب، تتبع الشحنات، وتحصيل الدفع عند الاستلام.'
    },
    {
      code: 'MRP',
      titleEn: 'Production & Manufacturing',
      titleAr: 'تخطيط وإدارة الإنتاج',
      subtitleEn: 'BOM & Operations',
      subtitleAr: 'التصنيع وخطوط الإنتاج',
      descEn: 'Bills of materials, raw material usage, costing, and batch tracking.',
      descAr: 'معادلات التصنيع، استهلاك الخامات، احتساب التكلفة، وأوامر التشغيل.'
    }
  ];

  ngOnInit(): void {
    this.route.queryParamMap.subscribe(params => {
      const serviceParam = params.get('service');
      if (serviceParam && this.servicesList.some(s => s.id === serviceParam)) {
        this.selectService(serviceParam, false);
      }
    });

    this.route.fragment.subscribe(fragment => {
      if (fragment && this.servicesList.some(s => s.id === fragment)) {
        this.selectService(fragment, false);
      }
    });
  }

  selectService(id: string, smoothScroll: boolean = true): void {
    this.selectedService.set(id);
    this.scrollToElement(id, smoothScroll);
  }

  private scrollToElement(elementId: string, smoothScroll: boolean = true): void {
    if (typeof document !== 'undefined') {
      setTimeout(() => {
        const element = document.getElementById(elementId);
        if (element) {
          const yOffset = -90;
          const y = element.getBoundingClientRect().top + window.pageYOffset + yOffset;
          window.scrollTo({ top: y, behavior: smoothScroll ? 'smooth' : 'auto' });
        }
      }, 50);
    }
  }
}
