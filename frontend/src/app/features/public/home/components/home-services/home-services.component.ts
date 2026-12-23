import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { LocalizationService } from '../../../../../core/services/localization.service';
import { SiteHeroService } from '../../../../../core/services/site-hero.service';
import { ServiceArtworkComponent } from '../../../../../shared/components/service-artwork/service-artwork.component';

export interface ServiceCard {
  id: string;
  titleEn: string;
  titleAr: string;
  descriptionEn: string;
  descriptionAr: string;
  icon: string;
  tagEn: string;
  tagAr: string;
}

@Component({
  selector: 'app-home-services',
  standalone: true,
  imports: [CommonModule, RouterLink, ServiceArtworkComponent],
  templateUrl: './home-services.component.html',
  styleUrl: './home-services.component.scss'
})
export class HomeServicesComponent implements OnInit {
  readonly loc = inject(LocalizationService);
  readonly siteHero = inject(SiteHeroService);
  activeServiceIndex = signal<number>(0);

  ngOnInit(): void {
    this.siteHero.ensureLoaded();
  }

  setActiveService(index: number): void {
    this.activeServiceIndex.set(index);
  }

  readonly services: ServiceCard[] = [
    {
      id: 'web',
      titleEn: 'Web Development',
      titleAr: 'تطوير تطبيقات الويب',
      descriptionEn: 'Modern, high-performance web applications tailored to your business needs, engineered for maximum speed, security, and scalability.',
      descriptionAr: 'تطبيقات ويب عصرية فائقة السرعة والأداء مصممة لتلبية متطلبات منشأتك وفق أعلى معايير الحماية وقابلية التوسع.',
      icon: 'code',
      tagEn: 'Web Solutions',
      tagAr: 'حلول الويب المتقدمة'
    },
    {
      id: 'mobile',
      titleEn: 'Mobile App Development',
      titleAr: 'تطوير تطبيقات الهواتف',
      descriptionEn: 'Cross-platform mobile apps that deliver native fluid performance, intuitive UX, and real commercial business value.',
      descriptionAr: 'تطبيقات هواتف ذكية متكاملة تجمع بين الأداء الأصيل الفائق وسلاسة الاستخدام وقيمة تجارية ملموسة لمشروعك.',
      icon: 'smartphone',
      tagEn: 'iOS & Android',
      tagAr: 'أنظمة iOS وأندرويد'
    },
    {
      id: 'ai',
      titleEn: 'AI Solutions',
      titleAr: 'حلول الذكاء الاصطناعي',
      descriptionEn: 'Intelligent automation, tailored machine learning workflows, and LLM-powered interfaces to optimize enterprise operations.',
      descriptionAr: 'أتمتة ذكية وتدفقات تعلم آلي متخصصة وحلول نماذج لغوية (LLM) دقيقة لتحسين كفاءة العمليات التشغيلية.',
      icon: 'cpu',
      tagEn: 'GenAI & Inference',
      tagAr: 'استدلال ونماذج ذكية'
    },
    {
      id: 'saas',
      titleEn: 'SaaS Development',
      titleAr: 'تطوير منصات SaaS',
      descriptionEn: 'Scalable and multi-tenant SaaS platforms engineered with isolated data schemas, subscription management, and elastic growth.',
      descriptionAr: 'منصات سحابية متعددة المستأجرين مبنية بعزل بيانات محكم وإدارة اشتراكات مؤتمتة وقابلية توسع مرنة.',
      icon: 'layers',
      tagEn: 'Multi-Tenant Cloud',
      tagAr: 'معمارية سحابية مرنة'
    },
    {
      id: 'erp',
      titleEn: 'ERP & Business Systems',
      titleAr: 'أنظمة إدارة الأعمال (ERP)',
      descriptionEn: 'Custom business systems (ERP, CRM, HRM, Inventory) built to streamline your internal operations, eliminate friction, and boost productivity.',
      descriptionAr: 'أنظمة مؤسسية مخصصة (ERP، CRM، مخازن، محاسبة) صممت لتبسيط عملياتك التشغيلية ومضاعفة إنتاجية فرق العمل.',
      icon: 'grid',
      tagEn: 'Enterprise Core',
      tagAr: 'أنظمة تشغيل مركزية'
    }
  ];
}
