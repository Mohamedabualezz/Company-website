import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { SiteHeroService } from '../../../../../core/services/site-hero.service';

export interface MethodologyStage {
  step: string;
  phaseEn: string;
  phaseAr: string;
  titleEn: string;
  titleAr: string;
  descEn: string;
  descAr: string;
  deliverableEn: string;
  deliverableAr: string;
  calloutEn: string;
  calloutAr: string;
  deliverableIcon: 'doc' | 'layout' | 'code' | 'rocket' | 'chart';
  calloutIcon: 'target' | 'pen' | 'code' | 'flask' | 'trending';
}

@Component({
  selector: 'app-home-methodology',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './home-methodology.component.html',
  styleUrl: './home-methodology.component.scss'
})
export class HomeMethodologyComponent implements OnInit {
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);
  hoveredStage = signal<number | null>(null);

  ngOnInit(): void {
    this.siteHero.ensureLoaded();
  }

  setHoveredStage(index: number | null): void {
    this.hoveredStage.set(index);
  }

  readonly stages: MethodologyStage[] = [
    {
      step: '01',
      phaseEn: 'Stage 01',
      phaseAr: 'المرحلة 01',
      titleEn: 'Discovery & Analysis',
      titleAr: 'الاكتشاف والتحليل',
      descEn: 'Understand business goals and define clear requirements through focused discovery sessions.',
      descAr: 'فهم أهداف العمل وتحديد المتطلبات بدقة من خلال جلسات تحليلية واضحة.',
      deliverableEn: 'System Requirements Document',
      deliverableAr: 'وثيقة متطلبات النظام',
      calloutEn: 'We start by understanding your idea and goals to turn them into a clear, actionable plan.',
      calloutAr: 'نبدأ بفهم فكرتك وأهدافك لتحويلها إلى متطلبات واضحة وقابلة للتنفيذ.',
      deliverableIcon: 'doc',
      calloutIcon: 'target'
    },
    {
      step: '02',
      phaseEn: 'Stage 02',
      phaseAr: 'المرحلة 02',
      titleEn: 'Design & User Experience',
      titleAr: 'التصميم وهندسة الواجهات',
      descEn: 'Craft modern interfaces and smooth user flows engineered to elevate customer engagement.',
      descAr: 'تصميم تجربة مستخدم مميزة وواجهات عصرية تضمن سهولة الاستخدام.',
      deliverableEn: 'Interactive UI/UX Prototypes',
      deliverableAr: 'تصاميم واجهات تفاعلية (UI/UX)',
      calloutEn: 'We design an engaging, intuitive experience tailored to your business goals.',
      calloutAr: 'نصمم تجربة استخدام جذابة وبسيطة تناسب أهداف مشروعك.',
      deliverableIcon: 'layout',
      calloutIcon: 'pen'
    },
    {
      step: '03',
      phaseEn: 'Stage 03',
      phaseAr: 'المرحلة 03',
      titleEn: 'Development & Build',
      titleAr: 'التطوير والتنفيذ البرمجي',
      descEn: 'Transform approved designs into a fast, secure, and scalable working platform.',
      descAr: 'تحويل التصاميم إلى نظام فعال وسريع بأعلى معايير الجودة والأمان.',
      deliverableEn: 'Working Core Platform',
      deliverableAr: 'نسخة تعمل من النظام',
      calloutEn: 'We build your platform and deliver every required feature reliably.',
      calloutAr: 'نقوم ببناء النظام وتنفيذ جميع الوظائف المطلوبة بجودة عالية.',
      deliverableIcon: 'code',
      calloutIcon: 'code'
    },
    {
      step: '04',
      phaseEn: 'Stage 04',
      phaseAr: 'المرحلة 04',
      titleEn: 'Testing & Production Launch',
      titleAr: 'الاختبار والإطلاق للإنتاج',
      descEn: 'Run thorough quality, performance, and security checks before going live seamlessly.',
      descAr: 'اختبار شامل للنظام لضمان الجودة والأداء ثم إطلاقه للعمل بشكل رسمي.',
      deliverableEn: 'Production-Ready Platform',
      deliverableAr: 'نظام جاهز للاستخدام',
      calloutEn: 'We test every detail carefully to guarantee stability before launch.',
      calloutAr: 'نختبر النظام بدقة لضمان الاستقرار والأداء قبل الإطلاق الرسمي.',
      deliverableIcon: 'rocket',
      calloutIcon: 'flask'
    },
    {
      step: '05',
      phaseEn: 'Stage 05',
      phaseAr: 'المرحلة 05',
      titleEn: 'Support & Growth',
      titleAr: 'الدعم والمراقبة والتحسين المستمر',
      descEn: 'Continuous monitoring, proactive updates, and feature upgrades as your business grows.',
      descAr: 'متابعة أداء النظام وتقديم الدعم الفني والتحسينات المستمرة لنمو عملك.',
      deliverableEn: 'Higher Stability & Performance',
      deliverableAr: 'استقرار وأداء أعلى للنظام',
      calloutEn: 'We stay with you post-launch with ongoing technical support and growth.',
      calloutAr: 'نستمر معك بعد الإطلاق عبر الدعم الفني والمراقبة والتحسين المستمر.',
      deliverableIcon: 'chart',
      calloutIcon: 'trending'
    }
  ];
}
