import { Component, HostListener, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SiteHeroService, DEFAULT_HERO_SETTINGS } from '../../../core/services/site-hero.service';
import { AdminI18nService } from '../../../core/services/admin-i18n.service';
import { SiteHeroSettings, UpdateSiteHeroSettingsDto } from '../../../core/models/site-hero.model';
import {
  EditableAboutPillar,
  EditableAssuranceItem,
  EditableErpModuleItem,
  HomeSectionsContent,
  cloneDefaultHomeSections,
  parseHomeSectionsJson
} from '../../../core/models/home-sections.model';

export type HomeSectionKey =
  | 'hero'
  | 'services'
  | 'services-page'
  | 'projects'
  | 'projects-page'
  | 'clients-page'
  | 'founders-page'
  | 'contact-page'
  | 'methodology'
  | 'about'
  | 'partners'
  | 'cta'
  | 'visibility';

interface SectionHubCard {
  key: HomeSectionKey;
  order: string;
  icon: HomeSectionKey;
  titleAr: string;
  titleEn: string;
  descAr: string;
  descEn: string;
  quickLink?: string;
  quickLinkAr?: string;
  quickLinkEn?: string;
}

@Component({
  selector: 'app-admin-hero-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, RouterLink],
  templateUrl: './admin-hero-settings.component.html',
  styleUrl: './admin-hero-settings.component.scss'
})
export class AdminHeroSettingsComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly heroService = inject(SiteHeroService);
  readonly i18n = inject(AdminI18nService);

  readonly isLoading = signal<boolean>(true);
  readonly isSaving = signal<boolean>(false);
  readonly isUploading = signal<boolean>(false);
  readonly isUploadingVideo = signal<boolean>(false);
  readonly successMessage = signal<string | null>(null);
  readonly errorMessage = signal<string | null>(null);
  readonly lastUpdatedUtc = signal<string | null>(null);
  readonly previewLang = signal<'ar' | 'en'>('ar');

  readonly activeSection = signal<HomeSectionKey | null>(null);
  readonly sectionsDraft = signal<HomeSectionsContent>(cloneDefaultHomeSections());
  readonly sectionsDirty = signal<boolean>(false);
  readonly armedServiceDragIndex = signal<number | null>(null);
  readonly draggedServiceIndex = signal<number | null>(null);
  readonly dragOverServiceIndex = signal<number | null>(null);

  private lastSavedSnapshot: SiteHeroSettings | null = null;

  readonly hubCards: SectionHubCard[] = [
    {
      key: 'hero',
      order: '01',
      icon: 'hero',
      titleAr: 'الهيرو (الواجهة الرئيسية)',
      titleEn: 'Hero Section',
      descAr: 'الصورة أو الفيديو بالخلفية، شفافية الطبقة، العنوان المتحرك، الأزرار، والمميزات الأربع.',
      descEn: 'Background image or video, overlay opacity, headline, CTAs, highlights, and microcopy.'
    },
    {
      key: 'services',
      order: '02',
      icon: 'services',
      titleAr: 'سكشن الخدمات (الرئيسية)',
      titleEn: 'Services Section (Home)',
      descAr: 'عنوان القسم والشارة + تعديل وترتيب وإظهار/إخفاء كروت الخدمات الـ 5 وشريط الطلب المخصص.',
      descEn: 'Section heading, edit, reorder, and show/hide all 5 service cards, plus the custom project CTA strip.'
    },
    {
      key: 'services-page',
      order: '03',
      icon: 'services-page',
      titleAr: 'صفحة خدماتنا (/services)',
      titleEn: 'Services Page (/services)',
      descAr: 'تحكم كامل في كل نصوص صفحة «خدماتنا» بالناف بار + إظهار/إخفاء كل خدمة ووحدات ERP.',
      descEn: 'Full control over every text block on /services plus show/hide toggles for each service and ERP modules.',
      quickLink: '/services',
      quickLinkAr: 'معاينة الصفحة',
      quickLinkEn: 'View Page'
    },
    {
      key: 'projects',
      order: '04',
      icon: 'projects',
      titleAr: 'سكشن المشاريع المميزة',
      titleEn: 'Featured Projects',
      descAr: 'الشارة، العنوان، الوصف، وإظهار/إخفاء القسم في الصفحة الرئيسية.',
      descEn: 'Tag, title, subtitle, and visibility toggle for the featured projects showcase.',
      quickLink: '/admin/portfolio',
      quickLinkAr: 'إدارة المشاريع',
      quickLinkEn: 'Manage Projects'
    },
    {
      key: 'methodology',
      order: '05',
      icon: 'methodology',
      titleAr: 'منهجية العمل (إزاي بنشتغل)',
      titleEn: 'Work Methodology',
      descAr: 'عنوان القسم + تعديل تفاصيل المراحل الـ 5 بالكامل (العنوان، الوصف، الملاحظة، المخرجات).',
      descEn: 'Section heading and full editing of all 5 stages, callouts, and deliverables.'
    },
    {
      key: 'about',
      order: '06',
      icon: 'about',
      titleAr: 'سكشن من نحن',
      titleEn: 'About INVOX',
      descAr: 'العنوان والكلام الرئيسي + ضماناتنا الفعلية مع كل عميل + الكروت الصغيرة بالأسفل.',
      descEn: 'Main narrative, concrete client assurances, and the bottom value pillars.'
    },
    {
      key: 'partners',
      order: '07',
      icon: 'partners',
      titleAr: 'سكشن شركائنا',
      titleEn: 'Our Partners',
      descAr: 'العنوان، الجزء الملوّن، الوصف، وإظهار/إخفاء السكشن المتحرك ثلاثي الأبعاد.',
      descEn: 'Title, highlighted phrase, subtitle, and visibility toggle for the 3D carousel.',
      quickLink: '/admin/partners',
      quickLinkAr: 'إدارة الشركاء',
      quickLinkEn: 'Manage Partners'
    },
    {
      key: 'cta',
      order: '08',
      icon: 'cta',
      titleAr: 'بانر الدعوة لاتخاذ إجراء',
      titleEn: 'Bottom CTA Banner',
      descAr: 'البانر الختامي أسفل الصفحة الرئيسية: العنوان، الوصف، نص الزر، والنص التطميني.',
      descEn: 'Closing conversion banner: title, subtitle, button text, and reassuring microcopy.'
    },
    {
      key: 'projects-page',
      order: '09',
      icon: 'projects-page',
      titleAr: 'صفحة أعمالنا (/projects)',
      titleEn: 'Projects Page (/projects)',
      descAr: 'تحكم في عنوان ووصف صفحة «أعمالنا» بالناف بار، أسماء أزرار الفلاتر، وحالة القائمة الفارغة.',
      descEn: 'Control /projects header copy, filter pill labels, view button text, and empty state.',
      quickLink: '/admin/portfolio',
      quickLinkAr: 'إدارة المشاريع',
      quickLinkEn: 'Manage Portfolio'
    },
    {
      key: 'clients-page',
      order: '10',
      icon: 'clients-page',
      titleAr: 'صفحة عملاؤنا (/clients)',
      titleEn: 'Clients Page (/clients)',
      descAr: 'تحكم في عنوان ووصف صفحة «عملاؤنا» بالناف بار، نص زر زيارة الموقع، وإظهار/إخفاء الصفحة.',
      descEn: 'Control /clients header copy, website button label, empty state, and visibility.',
      quickLink: '/admin/showcase-clients',
      quickLinkAr: 'إدارة العملاء',
      quickLinkEn: 'Manage Clients'
    },
    {
      key: 'founders-page',
      order: '11',
      icon: 'founders-page',
      titleAr: 'صفحة المؤسسون (/founders)',
      titleEn: 'Founders Page (/founders)',
      descAr: 'تحكم في عنوان ووصف صفحة «المؤسسون» بالناف بار، تسمية التعليم، زر البورتفوليو، وإظهار/إخفاء الصفحة.',
      descEn: 'Control /founders header copy, education label, portfolio button, and visibility.',
      quickLink: '/admin/founders',
      quickLinkAr: 'إدارة المؤسسين',
      quickLinkEn: 'Manage Founders'
    },
    {
      key: 'contact-page',
      order: '12',
      icon: 'contact-page',
      titleAr: 'صفحة تواصل معنا (/contact)',
      titleEn: 'Contact Page (/contact)',
      descAr: 'تحكم في كل نصوص صفحة «تواصل معنا» بالناف بار: الهيدر، الاستشارة المجانية، نموذج الرسالة، ومنشئ المشاريع.',
      descEn: 'Control all copy on /contact: header, consultation box, builder callout, and contact form.',
      quickLink: '/admin/contact-info',
      quickLinkAr: 'بيانات التواصل',
      quickLinkEn: 'Contact Info'
    },
    {
      key: 'visibility',
      order: '13',
      icon: 'visibility',
      titleAr: 'إظهار وإخفاء الصفحات والأقسام',
      titleEn: 'Page & Section Visibility',
      descAr: 'التحكم السريع في ظهور صفحات الموقع في الناف بار والفوتر والصفحة الرئيسية.',
      descEn: 'Control which public pages and homepage sections are visible to visitors.'
    }
  ];

  readonly activeCard = computed(() => {
    const key = this.activeSection();
    if (!key) return null;
    return this.hubCards.find(c => c.key === key) ?? null;
  });

  readonly visiblePagesCount = computed(() => {
    const v = this.form.getRawValue();
    return [
      v.showServices !== false,
      v.showProjects !== false,
      v.showClients !== false,
      v.showPartners !== false,
      v.showFounders !== false,
      v.showContact !== false
    ].filter(Boolean).length;
  });

  form: FormGroup = this.fb.group({
    backgroundImageUrl: [DEFAULT_HERO_SETTINGS.backgroundImageUrl, [Validators.required, Validators.maxLength(600)]],
    backgroundVideoUrl: [DEFAULT_HERO_SETTINGS.backgroundVideoUrl, [Validators.maxLength(600)]],
    overlayOpacity: [DEFAULT_HERO_SETTINGS.overlayOpacity, [Validators.required, Validators.min(20), Validators.max(92)]],
    eyebrowAr: [DEFAULT_HERO_SETTINGS.eyebrowAr, [Validators.required, Validators.maxLength(160)]],
    eyebrowEn: [DEFAULT_HERO_SETTINGS.eyebrowEn, [Validators.required, Validators.maxLength(160)]],
    titleAr: [DEFAULT_HERO_SETTINGS.titleAr, [Validators.required, Validators.maxLength(200)]],
    titleEn: [DEFAULT_HERO_SETTINGS.titleEn, [Validators.required, Validators.maxLength(200)]],
    subtitleAr: [DEFAULT_HERO_SETTINGS.subtitleAr, [Validators.required, Validators.maxLength(600)]],
    subtitleEn: [DEFAULT_HERO_SETTINGS.subtitleEn, [Validators.required, Validators.maxLength(600)]],
    primaryCtaAr: [DEFAULT_HERO_SETTINGS.primaryCtaAr, [Validators.required, Validators.maxLength(80)]],
    primaryCtaEn: [DEFAULT_HERO_SETTINGS.primaryCtaEn, [Validators.required, Validators.maxLength(80)]],
    secondaryCtaAr: [DEFAULT_HERO_SETTINGS.secondaryCtaAr, [Validators.required, Validators.maxLength(80)]],
    secondaryCtaEn: [DEFAULT_HERO_SETTINGS.secondaryCtaEn, [Validators.required, Validators.maxLength(80)]],
    highlight1Ar: [DEFAULT_HERO_SETTINGS.highlight1Ar, [Validators.required, Validators.maxLength(120)]],
    highlight1En: [DEFAULT_HERO_SETTINGS.highlight1En, [Validators.required, Validators.maxLength(120)]],
    highlight2Ar: [DEFAULT_HERO_SETTINGS.highlight2Ar, [Validators.required, Validators.maxLength(120)]],
    highlight2En: [DEFAULT_HERO_SETTINGS.highlight2En, [Validators.required, Validators.maxLength(120)]],
    highlight3Ar: [DEFAULT_HERO_SETTINGS.highlight3Ar, [Validators.required, Validators.maxLength(120)]],
    highlight3En: [DEFAULT_HERO_SETTINGS.highlight3En, [Validators.required, Validators.maxLength(120)]],
    highlight4Ar: [DEFAULT_HERO_SETTINGS.highlight4Ar, [Validators.required, Validators.maxLength(120)]],
    highlight4En: [DEFAULT_HERO_SETTINGS.highlight4En, [Validators.required, Validators.maxLength(120)]],
    servicesTagAr: [DEFAULT_HERO_SETTINGS.servicesTagAr, [Validators.maxLength(120)]],
    servicesTagEn: [DEFAULT_HERO_SETTINGS.servicesTagEn, [Validators.maxLength(120)]],
    servicesTitleAr: [DEFAULT_HERO_SETTINGS.servicesTitleAr, [Validators.maxLength(200)]],
    servicesTitleEn: [DEFAULT_HERO_SETTINGS.servicesTitleEn, [Validators.maxLength(200)]],
    servicesTitleHighlightAr: [DEFAULT_HERO_SETTINGS.servicesTitleHighlightAr, [Validators.maxLength(120)]],
    servicesTitleHighlightEn: [DEFAULT_HERO_SETTINGS.servicesTitleHighlightEn, [Validators.maxLength(120)]],
    servicesSubtitleAr: [DEFAULT_HERO_SETTINGS.servicesSubtitleAr, [Validators.maxLength(500)]],
    servicesSubtitleEn: [DEFAULT_HERO_SETTINGS.servicesSubtitleEn, [Validators.maxLength(500)]],
    methodologyTagAr: [DEFAULT_HERO_SETTINGS.methodologyTagAr, [Validators.maxLength(120)]],
    methodologyTagEn: [DEFAULT_HERO_SETTINGS.methodologyTagEn, [Validators.maxLength(120)]],
    methodologyTitleAr: [DEFAULT_HERO_SETTINGS.methodologyTitleAr, [Validators.maxLength(200)]],
    methodologyTitleEn: [DEFAULT_HERO_SETTINGS.methodologyTitleEn, [Validators.maxLength(200)]],
    methodologyTitleHighlightAr: [DEFAULT_HERO_SETTINGS.methodologyTitleHighlightAr, [Validators.maxLength(120)]],
    methodologyTitleHighlightEn: [DEFAULT_HERO_SETTINGS.methodologyTitleHighlightEn, [Validators.maxLength(120)]],
    methodologySubtitleAr: [DEFAULT_HERO_SETTINGS.methodologySubtitleAr, [Validators.maxLength(500)]],
    methodologySubtitleEn: [DEFAULT_HERO_SETTINGS.methodologySubtitleEn, [Validators.maxLength(500)]],
    projectsTagAr: [DEFAULT_HERO_SETTINGS.projectsTagAr, [Validators.maxLength(120)]],
    projectsTagEn: [DEFAULT_HERO_SETTINGS.projectsTagEn, [Validators.maxLength(120)]],
    projectsTitleAr: [DEFAULT_HERO_SETTINGS.projectsTitleAr, [Validators.maxLength(200)]],
    projectsTitleEn: [DEFAULT_HERO_SETTINGS.projectsTitleEn, [Validators.maxLength(200)]],
    projectsSubtitleAr: [DEFAULT_HERO_SETTINGS.projectsSubtitleAr, [Validators.maxLength(500)]],
    projectsSubtitleEn: [DEFAULT_HERO_SETTINGS.projectsSubtitleEn, [Validators.maxLength(500)]],
    aboutTagAr: [DEFAULT_HERO_SETTINGS.aboutTagAr, [Validators.maxLength(120)]],
    aboutTagEn: [DEFAULT_HERO_SETTINGS.aboutTagEn, [Validators.maxLength(120)]],
    aboutTitleAr: [DEFAULT_HERO_SETTINGS.aboutTitleAr, [Validators.maxLength(200)]],
    aboutTitleEn: [DEFAULT_HERO_SETTINGS.aboutTitleEn, [Validators.maxLength(200)]],
    aboutSubtitleAr: [DEFAULT_HERO_SETTINGS.aboutSubtitleAr, [Validators.maxLength(600)]],
    aboutSubtitleEn: [DEFAULT_HERO_SETTINGS.aboutSubtitleEn, [Validators.maxLength(600)]],
    ctaTitleAr: [DEFAULT_HERO_SETTINGS.ctaTitleAr, [Validators.maxLength(200)]],
    ctaTitleEn: [DEFAULT_HERO_SETTINGS.ctaTitleEn, [Validators.maxLength(200)]],
    ctaSubtitleAr: [DEFAULT_HERO_SETTINGS.ctaSubtitleAr, [Validators.maxLength(500)]],
    ctaSubtitleEn: [DEFAULT_HERO_SETTINGS.ctaSubtitleEn, [Validators.maxLength(500)]],
    ctaButtonAr: [DEFAULT_HERO_SETTINGS.ctaButtonAr, [Validators.maxLength(80)]],
    ctaButtonEn: [DEFAULT_HERO_SETTINGS.ctaButtonEn, [Validators.maxLength(80)]],
    showServices: [DEFAULT_HERO_SETTINGS.showServices],
    showProjects: [DEFAULT_HERO_SETTINGS.showProjects],
    showClients: [DEFAULT_HERO_SETTINGS.showClients],
    showPartners: [DEFAULT_HERO_SETTINGS.showPartners],
    showFounders: [DEFAULT_HERO_SETTINGS.showFounders],
    showContact: [DEFAULT_HERO_SETTINGS.showContact]
  });

  ngOnInit(): void {
    this.previewLang.set(this.i18n.isRtl() ? 'ar' : 'en');
    this.loadSettings();
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.activeSection() && !this.isSaving() && !this.isUploading() && !this.isUploadingVideo()) {
      this.closeSection();
    }
  }

  @HostListener('document:mouseup')
  onDocumentMouseUp(): void {
    if (this.draggedServiceIndex() === null && this.armedServiceDragIndex() !== null) {
      this.armedServiceDragIndex.set(null);
    }
  }

  openSection(key: HomeSectionKey): void {
    this.successMessage.set(null);
    this.errorMessage.set(null);
    this.activeSection.set(key);
  }

  closeSection(): void {
    this.onServiceDragEnd();
    if (this.lastSavedSnapshot && (this.form.dirty || this.sectionsDirty())) {
      this.patchAll(this.lastSavedSnapshot);
    }
    this.activeSection.set(null);
    this.errorMessage.set(null);
  }

  getCardVisibility(key: HomeSectionKey): boolean | null {
    const v = this.form.getRawValue();
    switch (key) {
      case 'services':
      case 'services-page': return v.showServices !== false;
      case 'projects':
      case 'projects-page': return v.showProjects !== false;
      case 'clients-page': return v.showClients !== false;
      case 'founders-page': return v.showFounders !== false;
      case 'contact-page': return v.showContact !== false;
      case 'partners': return v.showPartners !== false;
      default: return null;
    }
  }

  getCardPreviewTitle(key: HomeSectionKey): string {
    const v = this.form.getRawValue();
    const s = this.sectionsDraft();
    const ar = this.i18n.isRtl();
    switch (key) {
      case 'hero': return (ar ? v.titleAr : v.titleEn) || '';
      case 'services': return (ar ? v.servicesTitleAr : v.servicesTitleEn) || '';
      case 'services-page': return (ar ? s.servicesPageTitleAr : s.servicesPageTitleEn) || '';
      case 'projects': return (ar ? v.projectsTitleAr : v.projectsTitleEn) || '';
      case 'projects-page': return (ar ? s.projectsPageTitleAr : s.projectsPageTitleEn) || '';
      case 'clients-page': return (ar ? s.clientsPageTitleAr : s.clientsPageTitleEn) || '';
      case 'founders-page': return (ar ? s.foundersPageTitleAr : s.foundersPageTitleEn) || '';
      case 'contact-page': return (ar ? s.contactPageTitleAr : s.contactPageTitleEn) || '';
      case 'methodology': return (ar ? v.methodologyTitleAr : v.methodologyTitleEn) || '';
      case 'about': return (ar ? v.aboutTitleAr : v.aboutTitleEn) || '';
      case 'partners': return `${ar ? s.partnersTitleAr : s.partnersTitleEn} ${ar ? s.partnersTitleHighlightAr : s.partnersTitleHighlightEn}`.trim();
      case 'cta': return (ar ? v.ctaTitleAr : v.ctaTitleEn) || '';
      case 'visibility':
        return ar
          ? `${this.visiblePagesCount()} من 6 صفحات ظاهرة حاليًا`
          : `${this.visiblePagesCount()} of 6 pages currently visible`;
    }
  }

  getCardMeta(key: HomeSectionKey): string {
    const v = this.form.getRawValue();
    const s = this.sectionsDraft();
    const ar = this.i18n.isRtl();
    switch (key) {
      case 'hero':
        if (v.backgroundVideoUrl?.trim()) {
          return ar ? 'خلفية فيديو • 4 مميزات' : 'Video bg • 4 highlights';
        }
        return ar ? 'خلفية صورة • 4 مميزات' : 'Image bg • 4 highlights';
      case 'services': {
        const visibleCount = s.servicesCards.filter(c => c.isVisible !== false).length;
        return ar ? `${visibleCount} من ${s.servicesCards.length} خدمات ظاهرة + شريط مخصص` : `${visibleCount} of ${s.servicesCards.length} services visible + custom CTA`;
      }
      case 'services-page': {
        const visibleCount = s.servicesPageItems.filter(c => c.isVisible !== false).length;
        const modCount = s.servicesPageErpModules.filter(m => m.isVisible !== false).length;
        return ar
          ? `${visibleCount} خدمات ظاهرة • ${s.servicesPageShowErpModules !== false ? modCount + ' وحدات ERP' : 'وحدات ERP مخفية'}`
          : `${visibleCount} visible services • ${s.servicesPageShowErpModules !== false ? modCount + ' ERP modules' : 'ERP modules hidden'}`;
      }
      case 'projects':
        return ar ? 'عناوين السكشن + رابط إدارة المشاريع' : 'Headings + portfolio link';
      case 'projects-page':
        return ar ? 'عنوان الصفحة • الفلاتر • رابط إدارة المشاريع' : 'Header • Filters • Portfolio link';
      case 'clients-page':
        return ar ? 'عنوان الصفحة • الأزرار • رابط إدارة العملاء' : 'Header • Buttons • Clients link';
      case 'founders-page':
        return ar ? 'عنوان الصفحة • التسميات • رابط إدارة المؤسسين' : 'Header • Labels • Founders link';
      case 'contact-page':
        return ar ? 'الهيدر • الاستشارة • النموذج • رابط التواصل' : 'Header • Consultation • Form • Contact link';
      case 'methodology':
        return ar ? `${s.methodologyStages.length} مراحل تفصيلية` : `${s.methodologyStages.length} detailed stages`;
      case 'about':
        return ar ? `${s.aboutAssurances.length} ضمانات • ${s.aboutPillars.length} كروت سفلية` : `${s.aboutAssurances.length} guarantees • ${s.aboutPillars.length} pillars`;
      case 'partners':
        return ar ? 'عناوين السكشن + رابط إدارة الشركاء' : 'Headings + partners link';
      case 'cta':
        return ar ? `زر: ${v.ctaButtonAr}` : `CTA: ${v.ctaButtonEn}`;
      case 'visibility':
        return ar ? 'الناف بار • الفوتر • الرئيسية' : 'Navbar • Footer • Home';
    }
  }

  markSectionsDirty(): void {
    this.sectionsDirty.set(true);
  }

  /**
   * Keeps service visibility synchronized across both the Homepage cards and the /services page.
   */
  setServiceVisibility(serviceId: string, isVisible: boolean): void {
    this.sectionsDraft.update(s => ({
      ...s,
      servicesCards: s.servicesCards.map(c => c.id === serviceId ? { ...c, isVisible } : c),
      servicesPageItems: s.servicesPageItems.map(item => item.id === serviceId ? { ...item, isVisible } : item)
    }));
    this.markSectionsDirty();
  }

  getHomeServiceSlot(serviceId: string): 'primary' | 'secondary' | 'hidden' {
    const draft = this.sectionsDraft();
    const hiddenPageIds = new Set(
      (draft.servicesPageItems ?? [])
        .filter(item => item.isVisible === false)
        .map(item => item.id)
    );
    const visibleIds = draft.servicesCards
      .filter(c => c.isVisible !== false && !hiddenPageIds.has(c.id))
      .map(c => c.id);
    const pos = visibleIds.indexOf(serviceId);
    if (pos === -1) return 'hidden';
    return pos < 3 ? 'primary' : 'secondary';
  }

  moveServiceCard(index: number, direction: -1 | 1): void {
    this.reorderServiceCard(index, index + direction);
  }

  reorderServiceCard(fromIndex: number, toIndex: number): void {
    const cards = this.sectionsDraft().servicesCards;
    if (
      fromIndex === toIndex ||
      fromIndex < 0 ||
      toIndex < 0 ||
      fromIndex >= cards.length ||
      toIndex >= cards.length
    ) {
      return;
    }

    this.sectionsDraft.update(s => {
      const next = [...s.servicesCards];
      const [moved] = next.splice(fromIndex, 1);
      next.splice(toIndex, 0, moved);
      return { ...s, servicesCards: next };
    });
    this.markSectionsDirty();
  }

  armServiceDrag(index: number): void {
    this.armedServiceDragIndex.set(index);
  }

  onServiceDragStart(event: DragEvent, index: number): void {
    if (this.armedServiceDragIndex() !== index) {
      event.preventDefault();
      return;
    }
    this.draggedServiceIndex.set(index);
    this.dragOverServiceIndex.set(index);
    if (event.dataTransfer) {
      event.dataTransfer.effectAllowed = 'move';
      event.dataTransfer.setData('text/plain', String(index));
    }
  }

  onServiceDragOver(event: DragEvent, index: number): void {
    if (this.draggedServiceIndex() === null) {
      return;
    }
    event.preventDefault();
    if (event.dataTransfer) {
      event.dataTransfer.dropEffect = 'move';
    }
    if (this.dragOverServiceIndex() !== index) {
      this.dragOverServiceIndex.set(index);
    }
  }

  onServiceDragLeave(event: DragEvent, index: number): void {
    const current = event.currentTarget as HTMLElement | null;
    const related = event.relatedTarget as Node | null;
    if (current && related && current.contains(related)) {
      return;
    }
    if (this.dragOverServiceIndex() === index) {
      this.dragOverServiceIndex.set(null);
    }
  }

  onServiceDrop(event: DragEvent, toIndex: number): void {
    const fromIndex = this.draggedServiceIndex();
    if (fromIndex === null) {
      return;
    }
    event.preventDefault();
    this.reorderServiceCard(fromIndex, toIndex);
    this.onServiceDragEnd();
  }

  onServiceDragEnd(): void {
    this.armedServiceDragIndex.set(null);
    this.draggedServiceIndex.set(null);
    this.dragOverServiceIndex.set(null);
  }

  addServiceHighlight(serviceIndex: number, lang: 'ar' | 'en'): void {
    this.sectionsDraft.update(s => {
      const items = s.servicesPageItems.map((item, idx) => {
        if (idx !== serviceIndex) return item;
        return lang === 'ar'
          ? { ...item, highlightsAr: [...item.highlightsAr, ''] }
          : { ...item, highlightsEn: [...item.highlightsEn, ''] };
      });
      return { ...s, servicesPageItems: items };
    });
    this.markSectionsDirty();
  }

  removeServiceHighlight(serviceIndex: number, lang: 'ar' | 'en', itemIndex: number): void {
    this.sectionsDraft.update(s => {
      const items = s.servicesPageItems.map((item, idx) => {
        if (idx !== serviceIndex) return item;
        return lang === 'ar'
          ? { ...item, highlightsAr: item.highlightsAr.filter((_, i) => i !== itemIndex) }
          : { ...item, highlightsEn: item.highlightsEn.filter((_, i) => i !== itemIndex) };
      });
      return { ...s, servicesPageItems: items };
    });
    this.markSectionsDirty();
  }

  updateServiceHighlight(serviceIndex: number, lang: 'ar' | 'en', itemIndex: number, value: string): void {
    this.sectionsDraft.update(s => {
      const items = s.servicesPageItems.map((item, idx) => {
        if (idx !== serviceIndex) return item;
        return lang === 'ar'
          ? { ...item, highlightsAr: item.highlightsAr.map((v, i) => i === itemIndex ? value : v) }
          : { ...item, highlightsEn: item.highlightsEn.map((v, i) => i === itemIndex ? value : v) };
      });
      return { ...s, servicesPageItems: items };
    });
    this.markSectionsDirty();
  }

  addServiceCapability(serviceIndex: number, lang: 'ar' | 'en'): void {
    this.sectionsDraft.update(s => {
      const items = s.servicesPageItems.map((item, idx) => {
        if (idx !== serviceIndex) return item;
        return lang === 'ar'
          ? { ...item, capabilitiesAr: [...item.capabilitiesAr, ''] }
          : { ...item, capabilitiesEn: [...item.capabilitiesEn, ''] };
      });
      return { ...s, servicesPageItems: items };
    });
    this.markSectionsDirty();
  }

  removeServiceCapability(serviceIndex: number, lang: 'ar' | 'en', itemIndex: number): void {
    this.sectionsDraft.update(s => {
      const items = s.servicesPageItems.map((item, idx) => {
        if (idx !== serviceIndex) return item;
        return lang === 'ar'
          ? { ...item, capabilitiesAr: item.capabilitiesAr.filter((_, i) => i !== itemIndex) }
          : { ...item, capabilitiesEn: item.capabilitiesEn.filter((_, i) => i !== itemIndex) };
      });
      return { ...s, servicesPageItems: items };
    });
    this.markSectionsDirty();
  }

  updateServiceCapability(serviceIndex: number, lang: 'ar' | 'en', itemIndex: number, value: string): void {
    this.sectionsDraft.update(s => {
      const items = s.servicesPageItems.map((item, idx) => {
        if (idx !== serviceIndex) return item;
        return lang === 'ar'
          ? { ...item, capabilitiesAr: item.capabilitiesAr.map((v, i) => i === itemIndex ? value : v) }
          : { ...item, capabilitiesEn: item.capabilitiesEn.map((v, i) => i === itemIndex ? value : v) };
      });
      return { ...s, servicesPageItems: items };
    });
    this.markSectionsDirty();
  }

  addErpModule(): void {
    const nextIdx = this.sectionsDraft().servicesPageErpModules.length + 1;
    const nextMod: EditableErpModuleItem = {
      code: `MOD${nextIdx}`,
      titleAr: 'وحدة جديدة',
      titleEn: 'New Module',
      subtitleAr: 'وصف مختصر',
      subtitleEn: 'Short subtitle',
      descAr: 'وصف تفاصيل الوحدة وفائدتها التشغيلية.',
      descEn: 'Description of this module and its operational value.',
      isVisible: true
    };
    this.sectionsDraft.update(s => ({
      ...s,
      servicesPageErpModules: [...s.servicesPageErpModules, nextMod]
    }));
    this.markSectionsDirty();
  }

  removeErpModule(index: number): void {
    this.sectionsDraft.update(s => ({
      ...s,
      servicesPageErpModules: s.servicesPageErpModules.filter((_, i) => i !== index)
    }));
    this.markSectionsDirty();
  }

  trackByIndex(index: number): number {
    return index;
  }

  addAssurance(): void {
    const nextItem: EditableAssuranceItem = {
      icon: 'shield',
      titleAr: 'ضمان جديد',
      titleEn: 'New Guarantee'
    };
    this.sectionsDraft.update(s => ({
      ...s,
      aboutAssurances: [...s.aboutAssurances, nextItem]
    }));
    this.markSectionsDirty();
  }

  removeAssurance(index: number): void {
    this.sectionsDraft.update(s => ({
      ...s,
      aboutAssurances: s.aboutAssurances.filter((_, i) => i !== index)
    }));
    this.markSectionsDirty();
  }

  addPillar(): void {
    const nextNum = String(this.sectionsDraft().aboutPillars.length + 1).padStart(2, '0');
    const nextItem: EditableAboutPillar = {
      num: nextNum,
      icon: 'compass',
      titleAr: 'عنوان الركيزة',
      titleEn: 'Pillar Title',
      descAr: 'وصف مختصر يوضح القيمة المضافة للعميل.',
      descEn: 'Brief description highlighting client value.'
    };
    this.sectionsDraft.update(s => ({
      ...s,
      aboutPillars: [...s.aboutPillars, nextItem]
    }));
    this.markSectionsDirty();
  }

  removePillar(index: number): void {
    this.sectionsDraft.update(s => ({
      ...s,
      aboutPillars: s.aboutPillars.filter((_, i) => i !== index)
    }));
    this.markSectionsDirty();
  }

  get previewBgCss(): string {
    const url = (this.form.get('backgroundImageUrl')?.value || DEFAULT_HERO_SETTINGS.backgroundImageUrl).trim();
    const safeUrl = url.replace(/"/g, '%22').replace(/'/g, '%27');
    return `url("${safeUrl}")`;
  }

  get previewVideoUrl(): string | null {
    const raw = (this.form.get('backgroundVideoUrl')?.value || '').trim();
    if (!raw) return null;
    if (raw.startsWith('/') || /^https?:\/\//i.test(raw)) return raw;
    return `/${raw}`;
  }

  get previewOverlayRgba(): string {
    const raw = Number(this.form.get('overlayOpacity')?.value ?? DEFAULT_HERO_SETTINGS.overlayOpacity);
    const alpha = Math.min(92, Math.max(20, raw)) / 100;
    return `rgba(15, 31, 53, ${alpha.toFixed(2)})`;
  }

  loadSettings(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.heroService.getPublicSettings().subscribe({
      next: (data) => {
        this.lastSavedSnapshot = { ...data };
        this.patchAll(data);
        this.lastUpdatedUtc.set(data.updatedAtUtc);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set(this.i18n.t('heroSettingsLoadError'));
        this.isLoading.set(false);
      }
    });
  }

  onBackgroundSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) return;

    const allowed = ['image/jpeg', 'image/jpg', 'image/png', 'image/webp'];
    if (!allowed.includes(file.type) || file.size > 8 * 1024 * 1024) {
      this.errorMessage.set(this.i18n.t('heroSettingsFileError'));
      return;
    }

    this.isUploading.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.heroService.uploadBackground(file).subscribe({
      next: (res) => {
        this.form.patchValue({ backgroundImageUrl: res.imageUrl });
        this.form.markAsDirty();
        this.isUploading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err?.error?.message || this.i18n.t('heroSettingsFileError'));
        this.isUploading.set(false);
      }
    });
  }

  resetBackgroundToDefault(): void {
    this.form.patchValue({ backgroundImageUrl: DEFAULT_HERO_SETTINGS.backgroundImageUrl });
    this.form.markAsDirty();
  }

  onVideoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) return;

    const allowed = ['video/mp4', 'video/webm'];
    if (!allowed.includes(file.type) || file.size > 35 * 1024 * 1024) {
      this.errorMessage.set(this.i18n.t('heroSettingsVideoFileError'));
      return;
    }

    this.isUploadingVideo.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.heroService.uploadBackgroundVideo(file).subscribe({
      next: (res) => {
        this.form.patchValue({ backgroundVideoUrl: res.videoUrl });
        this.form.markAsDirty();
        this.isUploadingVideo.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err?.error?.message || this.i18n.t('heroSettingsVideoFileError'));
        this.isUploadingVideo.set(false);
      }
    });
  }

  clearBackgroundVideo(): void {
    this.form.patchValue({ backgroundVideoUrl: '' });
    this.form.markAsDirty();
  }

  enforceMuted(event: Event): void {
    const video = event.target as HTMLVideoElement | null;
    if (!video) return;
    if (!video.muted) video.muted = true;
    if (video.volume !== 0) video.volume = 0;
  }

  resetActiveSection(): void {
    const key = this.activeSection();
    if (!key) return;
    const defaults = cloneDefaultHomeSections();

    switch (key) {
      case 'hero':
        this.form.patchValue({
          eyebrowAr: DEFAULT_HERO_SETTINGS.eyebrowAr,
          eyebrowEn: DEFAULT_HERO_SETTINGS.eyebrowEn,
          titleAr: DEFAULT_HERO_SETTINGS.titleAr,
          titleEn: DEFAULT_HERO_SETTINGS.titleEn,
          subtitleAr: DEFAULT_HERO_SETTINGS.subtitleAr,
          subtitleEn: DEFAULT_HERO_SETTINGS.subtitleEn,
          primaryCtaAr: DEFAULT_HERO_SETTINGS.primaryCtaAr,
          primaryCtaEn: DEFAULT_HERO_SETTINGS.primaryCtaEn,
          secondaryCtaAr: DEFAULT_HERO_SETTINGS.secondaryCtaAr,
          secondaryCtaEn: DEFAULT_HERO_SETTINGS.secondaryCtaEn,
          highlight1Ar: DEFAULT_HERO_SETTINGS.highlight1Ar,
          highlight1En: DEFAULT_HERO_SETTINGS.highlight1En,
          highlight2Ar: DEFAULT_HERO_SETTINGS.highlight2Ar,
          highlight2En: DEFAULT_HERO_SETTINGS.highlight2En,
          highlight3Ar: DEFAULT_HERO_SETTINGS.highlight3Ar,
          highlight3En: DEFAULT_HERO_SETTINGS.highlight3En,
          highlight4Ar: DEFAULT_HERO_SETTINGS.highlight4Ar,
          highlight4En: DEFAULT_HERO_SETTINGS.highlight4En
        });
        this.sectionsDraft.update(s => ({
          ...s,
          heroMicrocopyAr: defaults.heroMicrocopyAr,
          heroMicrocopyEn: defaults.heroMicrocopyEn
        }));
        break;

      case 'services':
        this.form.patchValue({
          servicesTagAr: DEFAULT_HERO_SETTINGS.servicesTagAr,
          servicesTagEn: DEFAULT_HERO_SETTINGS.servicesTagEn,
          servicesTitleAr: DEFAULT_HERO_SETTINGS.servicesTitleAr,
          servicesTitleEn: DEFAULT_HERO_SETTINGS.servicesTitleEn,
          servicesTitleHighlightAr: DEFAULT_HERO_SETTINGS.servicesTitleHighlightAr,
          servicesTitleHighlightEn: DEFAULT_HERO_SETTINGS.servicesTitleHighlightEn,
          servicesSubtitleAr: DEFAULT_HERO_SETTINGS.servicesSubtitleAr,
          servicesSubtitleEn: DEFAULT_HERO_SETTINGS.servicesSubtitleEn
        });
        this.sectionsDraft.update(s => ({
          ...s,
          servicesCards: defaults.servicesCards,
          servicesCustomCtaAr: defaults.servicesCustomCtaAr,
          servicesCustomCtaEn: defaults.servicesCustomCtaEn,
          servicesCustomBtnAr: defaults.servicesCustomBtnAr,
          servicesCustomBtnEn: defaults.servicesCustomBtnEn
        }));
        break;

      case 'services-page':
        this.sectionsDraft.update(s => ({
          ...s,
          servicesPageTagAr: defaults.servicesPageTagAr,
          servicesPageTagEn: defaults.servicesPageTagEn,
          servicesPageTitleAr: defaults.servicesPageTitleAr,
          servicesPageTitleEn: defaults.servicesPageTitleEn,
          servicesPageSubtitleAr: defaults.servicesPageSubtitleAr,
          servicesPageSubtitleEn: defaults.servicesPageSubtitleEn,
          servicesPageItems: defaults.servicesPageItems,
          servicesPageShowErpModules: defaults.servicesPageShowErpModules,
          servicesPageErpBadgeAr: defaults.servicesPageErpBadgeAr,
          servicesPageErpBadgeEn: defaults.servicesPageErpBadgeEn,
          servicesPageErpTitleAr: defaults.servicesPageErpTitleAr,
          servicesPageErpTitleEn: defaults.servicesPageErpTitleEn,
          servicesPageErpSubtitleAr: defaults.servicesPageErpSubtitleAr,
          servicesPageErpSubtitleEn: defaults.servicesPageErpSubtitleEn,
          servicesPageErpModules: defaults.servicesPageErpModules,
          servicesPageCtaTitleAr: defaults.servicesPageCtaTitleAr,
          servicesPageCtaTitleEn: defaults.servicesPageCtaTitleEn,
          servicesPageCtaSubtitleAr: defaults.servicesPageCtaSubtitleAr,
          servicesPageCtaSubtitleEn: defaults.servicesPageCtaSubtitleEn,
          servicesPageCtaBtnAr: defaults.servicesPageCtaBtnAr,
          servicesPageCtaBtnEn: defaults.servicesPageCtaBtnEn,
          servicesCards: s.servicesCards.map(c => ({ ...c, isVisible: true }))
        }));
        break;

      case 'projects':
        this.form.patchValue({
          projectsTagAr: DEFAULT_HERO_SETTINGS.projectsTagAr,
          projectsTagEn: DEFAULT_HERO_SETTINGS.projectsTagEn,
          projectsTitleAr: DEFAULT_HERO_SETTINGS.projectsTitleAr,
          projectsTitleEn: DEFAULT_HERO_SETTINGS.projectsTitleEn,
          projectsSubtitleAr: DEFAULT_HERO_SETTINGS.projectsSubtitleAr,
          projectsSubtitleEn: DEFAULT_HERO_SETTINGS.projectsSubtitleEn
        });
        break;

      case 'methodology':
        this.form.patchValue({
          methodologyTagAr: DEFAULT_HERO_SETTINGS.methodologyTagAr,
          methodologyTagEn: DEFAULT_HERO_SETTINGS.methodologyTagEn,
          methodologyTitleAr: DEFAULT_HERO_SETTINGS.methodologyTitleAr,
          methodologyTitleEn: DEFAULT_HERO_SETTINGS.methodologyTitleEn,
          methodologyTitleHighlightAr: DEFAULT_HERO_SETTINGS.methodologyTitleHighlightAr,
          methodologyTitleHighlightEn: DEFAULT_HERO_SETTINGS.methodologyTitleHighlightEn,
          methodologySubtitleAr: DEFAULT_HERO_SETTINGS.methodologySubtitleAr,
          methodologySubtitleEn: DEFAULT_HERO_SETTINGS.methodologySubtitleEn
        });
        this.sectionsDraft.update(s => ({
          ...s,
          methodologyStages: defaults.methodologyStages
        }));
        break;

      case 'about':
        this.form.patchValue({
          aboutTagAr: DEFAULT_HERO_SETTINGS.aboutTagAr,
          aboutTagEn: DEFAULT_HERO_SETTINGS.aboutTagEn,
          aboutTitleAr: DEFAULT_HERO_SETTINGS.aboutTitleAr,
          aboutTitleEn: DEFAULT_HERO_SETTINGS.aboutTitleEn,
          aboutSubtitleAr: DEFAULT_HERO_SETTINGS.aboutSubtitleAr,
          aboutSubtitleEn: DEFAULT_HERO_SETTINGS.aboutSubtitleEn
        });
        this.sectionsDraft.update(s => ({
          ...s,
          aboutAssurancesHeadingAr: defaults.aboutAssurancesHeadingAr,
          aboutAssurancesHeadingEn: defaults.aboutAssurancesHeadingEn,
          aboutAssurances: defaults.aboutAssurances,
          aboutPillars: defaults.aboutPillars
        }));
        break;

      case 'partners':
        this.sectionsDraft.update(s => ({
          ...s,
          partnersTitleAr: defaults.partnersTitleAr,
          partnersTitleHighlightAr: defaults.partnersTitleHighlightAr,
          partnersTitleEn: defaults.partnersTitleEn,
          partnersTitleHighlightEn: defaults.partnersTitleHighlightEn,
          partnersSubtitleAr: defaults.partnersSubtitleAr,
          partnersSubtitleEn: defaults.partnersSubtitleEn
        }));
        break;

      case 'cta':
        this.form.patchValue({
          ctaTitleAr: DEFAULT_HERO_SETTINGS.ctaTitleAr,
          ctaTitleEn: DEFAULT_HERO_SETTINGS.ctaTitleEn,
          ctaSubtitleAr: DEFAULT_HERO_SETTINGS.ctaSubtitleAr,
          ctaSubtitleEn: DEFAULT_HERO_SETTINGS.ctaSubtitleEn,
          ctaButtonAr: DEFAULT_HERO_SETTINGS.ctaButtonAr,
          ctaButtonEn: DEFAULT_HERO_SETTINGS.ctaButtonEn
        });
        this.sectionsDraft.update(s => ({
          ...s,
          ctaMicrocopyAr: defaults.ctaMicrocopyAr,
          ctaMicrocopyEn: defaults.ctaMicrocopyEn
        }));
        break;

      case 'projects-page':
        this.sectionsDraft.update(s => ({
          ...s,
          projectsPageTagAr: defaults.projectsPageTagAr,
          projectsPageTagEn: defaults.projectsPageTagEn,
          projectsPageTitleAr: defaults.projectsPageTitleAr,
          projectsPageTitleEn: defaults.projectsPageTitleEn,
          projectsPageSubtitleAr: defaults.projectsPageSubtitleAr,
          projectsPageSubtitleEn: defaults.projectsPageSubtitleEn,
          projectsPageFilterAllAr: defaults.projectsPageFilterAllAr,
          projectsPageFilterAllEn: defaults.projectsPageFilterAllEn,
          projectsPageFilterWebAr: defaults.projectsPageFilterWebAr,
          projectsPageFilterWebEn: defaults.projectsPageFilterWebEn,
          projectsPageFilterMobileAr: defaults.projectsPageFilterMobileAr,
          projectsPageFilterMobileEn: defaults.projectsPageFilterMobileEn,
          projectsPageFilterAiAr: defaults.projectsPageFilterAiAr,
          projectsPageFilterAiEn: defaults.projectsPageFilterAiEn,
          projectsPageFilterSaasAr: defaults.projectsPageFilterSaasAr,
          projectsPageFilterSaasEn: defaults.projectsPageFilterSaasEn,
          projectsPageFilterErpAr: defaults.projectsPageFilterErpAr,
          projectsPageFilterErpEn: defaults.projectsPageFilterErpEn,
          projectsPageViewBtnAr: defaults.projectsPageViewBtnAr,
          projectsPageViewBtnEn: defaults.projectsPageViewBtnEn,
          projectsPageEmptyTitleAr: defaults.projectsPageEmptyTitleAr,
          projectsPageEmptyTitleEn: defaults.projectsPageEmptyTitleEn,
          projectsPageEmptyDescAr: defaults.projectsPageEmptyDescAr,
          projectsPageEmptyDescEn: defaults.projectsPageEmptyDescEn
        }));
        break;

      case 'clients-page':
        this.sectionsDraft.update(s => ({
          ...s,
          clientsPageTagAr: defaults.clientsPageTagAr,
          clientsPageTagEn: defaults.clientsPageTagEn,
          clientsPageTitleAr: defaults.clientsPageTitleAr,
          clientsPageTitleEn: defaults.clientsPageTitleEn,
          clientsPageSubtitleAr: defaults.clientsPageSubtitleAr,
          clientsPageSubtitleEn: defaults.clientsPageSubtitleEn,
          clientsPageEmptyTitleAr: defaults.clientsPageEmptyTitleAr,
          clientsPageEmptyTitleEn: defaults.clientsPageEmptyTitleEn,
          clientsPageEmptyDescAr: defaults.clientsPageEmptyDescAr,
          clientsPageEmptyDescEn: defaults.clientsPageEmptyDescEn,
          clientsPageVisitBtnAr: defaults.clientsPageVisitBtnAr,
          clientsPageVisitBtnEn: defaults.clientsPageVisitBtnEn
        }));
        break;

      case 'founders-page':
        this.sectionsDraft.update(s => ({
          ...s,
          foundersPageTagAr: defaults.foundersPageTagAr,
          foundersPageTagEn: defaults.foundersPageTagEn,
          foundersPageTitleAr: defaults.foundersPageTitleAr,
          foundersPageTitleEn: defaults.foundersPageTitleEn,
          foundersPageSubtitleAr: defaults.foundersPageSubtitleAr,
          foundersPageSubtitleEn: defaults.foundersPageSubtitleEn,
          foundersPageEmptyTitleAr: defaults.foundersPageEmptyTitleAr,
          foundersPageEmptyTitleEn: defaults.foundersPageEmptyTitleEn,
          foundersPageEmptyDescAr: defaults.foundersPageEmptyDescAr,
          foundersPageEmptyDescEn: defaults.foundersPageEmptyDescEn,
          foundersPageEducationLabelAr: defaults.foundersPageEducationLabelAr,
          foundersPageEducationLabelEn: defaults.foundersPageEducationLabelEn,
          foundersPagePortfolioBtnAr: defaults.foundersPagePortfolioBtnAr,
          foundersPagePortfolioBtnEn: defaults.foundersPagePortfolioBtnEn
        }));
        break;

      case 'contact-page':
        this.sectionsDraft.update(s => ({
          ...s,
          contactPageTagAr: defaults.contactPageTagAr,
          contactPageTagEn: defaults.contactPageTagEn,
          contactPageTitleAr: defaults.contactPageTitleAr,
          contactPageTitleEn: defaults.contactPageTitleEn,
          contactPageSubtitleAr: defaults.contactPageSubtitleAr,
          contactPageSubtitleEn: defaults.contactPageSubtitleEn,
          contactPageChannelsTitleAr: defaults.contactPageChannelsTitleAr,
          contactPageChannelsTitleEn: defaults.contactPageChannelsTitleEn,
          contactPageChannelsDescAr: defaults.contactPageChannelsDescAr,
          contactPageChannelsDescEn: defaults.contactPageChannelsDescEn,
          contactPageConsultBadgeAr: defaults.contactPageConsultBadgeAr,
          contactPageConsultBadgeEn: defaults.contactPageConsultBadgeEn,
          contactPageConsultTitleAr: defaults.contactPageConsultTitleAr,
          contactPageConsultTitleEn: defaults.contactPageConsultTitleEn,
          contactPageConsultDescAr: defaults.contactPageConsultDescAr,
          contactPageConsultDescEn: defaults.contactPageConsultDescEn,
          contactPageBuilderBadgeAr: defaults.contactPageBuilderBadgeAr,
          contactPageBuilderBadgeEn: defaults.contactPageBuilderBadgeEn,
          contactPageBuilderTitleAr: defaults.contactPageBuilderTitleAr,
          contactPageBuilderTitleEn: defaults.contactPageBuilderTitleEn,
          contactPageBuilderDescAr: defaults.contactPageBuilderDescAr,
          contactPageBuilderDescEn: defaults.contactPageBuilderDescEn,
          contactPageBuilderBtnAr: defaults.contactPageBuilderBtnAr,
          contactPageBuilderBtnEn: defaults.contactPageBuilderBtnEn,
          contactPageFormTitleAr: defaults.contactPageFormTitleAr,
          contactPageFormTitleEn: defaults.contactPageFormTitleEn,
          contactPageFormDescAr: defaults.contactPageFormDescAr,
          contactPageFormDescEn: defaults.contactPageFormDescEn,
          contactPageFormBtnAr: defaults.contactPageFormBtnAr,
          contactPageFormBtnEn: defaults.contactPageFormBtnEn
        }));
        break;

      case 'visibility':
        this.form.patchValue({
          showServices: true,
          showProjects: true,
          showClients: true,
          showPartners: true,
          showFounders: true,
          showContact: true
        });
        break;
    }

    this.form.markAsDirty();
    this.markSectionsDirty();
  }

  save(): void {
    this.successMessage.set(null);
    this.errorMessage.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.errorMessage.set(this.i18n.t('heroSettingsSaveError'));
      return;
    }

    const v = this.form.getRawValue();
    const dto: UpdateSiteHeroSettingsDto = {
      backgroundImageUrl: v.backgroundImageUrl.trim(),
      backgroundVideoUrl: (v.backgroundVideoUrl || '').trim() || null,
      overlayOpacity: Number(v.overlayOpacity),
      eyebrowAr: v.eyebrowAr.trim(),
      eyebrowEn: v.eyebrowEn.trim(),
      titleAr: v.titleAr.trim(),
      titleEn: v.titleEn.trim(),
      subtitleAr: v.subtitleAr.trim(),
      subtitleEn: v.subtitleEn.trim(),
      primaryCtaAr: v.primaryCtaAr.trim(),
      primaryCtaEn: v.primaryCtaEn.trim(),
      secondaryCtaAr: v.secondaryCtaAr.trim(),
      secondaryCtaEn: v.secondaryCtaEn.trim(),
      highlight1Ar: v.highlight1Ar.trim(),
      highlight1En: v.highlight1En.trim(),
      highlight2Ar: v.highlight2Ar.trim(),
      highlight2En: v.highlight2En.trim(),
      highlight3Ar: v.highlight3Ar.trim(),
      highlight3En: v.highlight3En.trim(),
      highlight4Ar: v.highlight4Ar.trim(),
      highlight4En: v.highlight4En.trim(),
      servicesTagAr: (v.servicesTagAr || '').trim(),
      servicesTagEn: (v.servicesTagEn || '').trim(),
      servicesTitleAr: (v.servicesTitleAr || '').trim(),
      servicesTitleEn: (v.servicesTitleEn || '').trim(),
      servicesTitleHighlightAr: (v.servicesTitleHighlightAr || '').trim(),
      servicesTitleHighlightEn: (v.servicesTitleHighlightEn || '').trim(),
      servicesSubtitleAr: (v.servicesSubtitleAr || '').trim(),
      servicesSubtitleEn: (v.servicesSubtitleEn || '').trim(),
      methodologyTagAr: (v.methodologyTagAr || '').trim(),
      methodologyTagEn: (v.methodologyTagEn || '').trim(),
      methodologyTitleAr: (v.methodologyTitleAr || '').trim(),
      methodologyTitleEn: (v.methodologyTitleEn || '').trim(),
      methodologyTitleHighlightAr: (v.methodologyTitleHighlightAr || '').trim(),
      methodologyTitleHighlightEn: (v.methodologyTitleHighlightEn || '').trim(),
      methodologySubtitleAr: (v.methodologySubtitleAr || '').trim(),
      methodologySubtitleEn: (v.methodologySubtitleEn || '').trim(),
      projectsTagAr: (v.projectsTagAr || '').trim(),
      projectsTagEn: (v.projectsTagEn || '').trim(),
      projectsTitleAr: (v.projectsTitleAr || '').trim(),
      projectsTitleEn: (v.projectsTitleEn || '').trim(),
      projectsSubtitleAr: (v.projectsSubtitleAr || '').trim(),
      projectsSubtitleEn: (v.projectsSubtitleEn || '').trim(),
      aboutTagAr: (v.aboutTagAr || '').trim(),
      aboutTagEn: (v.aboutTagEn || '').trim(),
      aboutTitleAr: (v.aboutTitleAr || '').trim(),
      aboutTitleEn: (v.aboutTitleEn || '').trim(),
      aboutSubtitleAr: (v.aboutSubtitleAr || '').trim(),
      aboutSubtitleEn: (v.aboutSubtitleEn || '').trim(),
      ctaTitleAr: (v.ctaTitleAr || '').trim(),
      ctaTitleEn: (v.ctaTitleEn || '').trim(),
      ctaSubtitleAr: (v.ctaSubtitleAr || '').trim(),
      ctaSubtitleEn: (v.ctaSubtitleEn || '').trim(),
      ctaButtonAr: (v.ctaButtonAr || '').trim(),
      ctaButtonEn: (v.ctaButtonEn || '').trim(),
      showServices: v.showServices !== false,
      showProjects: v.showProjects !== false,
      showClients: v.showClients !== false,
      showPartners: v.showPartners !== false,
      showFounders: v.showFounders !== false,
      showContact: v.showContact !== false,
      homeSectionsJson: JSON.stringify(this.sectionsDraft())
    };

    this.isSaving.set(true);
    this.heroService.updateSettings(dto).subscribe({
      next: (saved) => {
        this.lastSavedSnapshot = { ...saved };
        this.patchAll(saved);
        this.lastUpdatedUtc.set(saved.updatedAtUtc);
        this.successMessage.set(this.i18n.t('heroSettingsSavedSuccess'));
        this.isSaving.set(false);
      },
      error: (err) => {
        this.errorMessage.set(err?.error?.message || this.i18n.t('heroSettingsSaveError'));
        this.isSaving.set(false);
      }
    });
  }

  private patchAll(data: SiteHeroSettings): void {
    this.form.patchValue({
      backgroundImageUrl: data.backgroundImageUrl,
      backgroundVideoUrl: data.backgroundVideoUrl || '',
      overlayOpacity: data.overlayOpacity,
      eyebrowAr: data.eyebrowAr,
      eyebrowEn: data.eyebrowEn,
      titleAr: data.titleAr,
      titleEn: data.titleEn,
      subtitleAr: data.subtitleAr,
      subtitleEn: data.subtitleEn,
      primaryCtaAr: data.primaryCtaAr,
      primaryCtaEn: data.primaryCtaEn,
      secondaryCtaAr: data.secondaryCtaAr,
      secondaryCtaEn: data.secondaryCtaEn,
      highlight1Ar: data.highlight1Ar,
      highlight1En: data.highlight1En,
      highlight2Ar: data.highlight2Ar,
      highlight2En: data.highlight2En,
      highlight3Ar: data.highlight3Ar,
      highlight3En: data.highlight3En,
      highlight4Ar: data.highlight4Ar,
      highlight4En: data.highlight4En,
      servicesTagAr: data.servicesTagAr,
      servicesTagEn: data.servicesTagEn,
      servicesTitleAr: data.servicesTitleAr,
      servicesTitleEn: data.servicesTitleEn,
      servicesTitleHighlightAr: data.servicesTitleHighlightAr,
      servicesTitleHighlightEn: data.servicesTitleHighlightEn,
      servicesSubtitleAr: data.servicesSubtitleAr,
      servicesSubtitleEn: data.servicesSubtitleEn,
      methodologyTagAr: data.methodologyTagAr,
      methodologyTagEn: data.methodologyTagEn,
      methodologyTitleAr: data.methodologyTitleAr,
      methodologyTitleEn: data.methodologyTitleEn,
      methodologyTitleHighlightAr: data.methodologyTitleHighlightAr,
      methodologyTitleHighlightEn: data.methodologyTitleHighlightEn,
      methodologySubtitleAr: data.methodologySubtitleAr,
      methodologySubtitleEn: data.methodologySubtitleEn,
      projectsTagAr: data.projectsTagAr,
      projectsTagEn: data.projectsTagEn,
      projectsTitleAr: data.projectsTitleAr,
      projectsTitleEn: data.projectsTitleEn,
      projectsSubtitleAr: data.projectsSubtitleAr,
      projectsSubtitleEn: data.projectsSubtitleEn,
      aboutTagAr: data.aboutTagAr,
      aboutTagEn: data.aboutTagEn,
      aboutTitleAr: data.aboutTitleAr,
      aboutTitleEn: data.aboutTitleEn,
      aboutSubtitleAr: data.aboutSubtitleAr,
      aboutSubtitleEn: data.aboutSubtitleEn,
      ctaTitleAr: data.ctaTitleAr,
      ctaTitleEn: data.ctaTitleEn,
      ctaSubtitleAr: data.ctaSubtitleAr,
      ctaSubtitleEn: data.ctaSubtitleEn,
      ctaButtonAr: data.ctaButtonAr,
      ctaButtonEn: data.ctaButtonEn,
      showServices: data.showServices !== false,
      showProjects: data.showProjects !== false,
      showClients: data.showClients !== false,
      showPartners: data.showPartners !== false,
      showFounders: data.showFounders !== false,
      showContact: data.showContact !== false
    });
    this.sectionsDraft.set(parseHomeSectionsJson(data.homeSectionsJson));
    this.form.markAsPristine();
    this.sectionsDirty.set(false);
  }
}
