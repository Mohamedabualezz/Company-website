import { Injectable, inject, effect } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterStateSnapshot, TitleStrategy } from '@angular/router';
import { LocalizationService } from './localization.service';

const TITLE_AR_MAP: Record<string, string> = {
  'INVOX – Custom Software Solutions for Your Business Growth': 'إنفوكس – حلول برمجية مخصصة لنمو أعمالك',
  'Services – INVOX': 'خدماتنا – إنفوكس',
  'Projects & Case Studies – INVOX': 'أعمالنا ودراسات الحالة – إنفوكس',
  'Technical Case Study – INVOX': 'تفاصيل المشروع – إنفوكس',
  'Our Clients – INVOX': 'عملاؤنا – إنفوكس',
  'Founders – INVOX': 'المؤسسون – إنفوكس',
  'Contact Engineering – INVOX': 'تواصل معنا – إنفوكس',
  'Start a Project – INVOX': 'ابدأ مشروعك – إنفوكس',
  'Login – INVOX': 'تسجيل الدخول – إنفوكس',
  'Create Client Account – INVOX': 'إنشاء حساب عميل – إنفوكس',
  'Reset Password – INVOX': 'استعادة كلمة المرور – إنفوكس',
  'My Projects Portal – INVOX': 'بوابة مشاريعي – إنفوكس',
  'Executive Overview – INVOX Founder Admin': 'نظرة عامة – لوحة إدارة إنفوكس',
  'Project Requests – INVOX Founder Admin': 'طلبات المشاريع – لوحة إدارة إنفوكس',
  'Project Request Inspection – INVOX Founder Admin': 'تفاصيل طلب المشروع – لوحة إدارة إنفوكس',
  'Client Management – INVOX Founder Admin': 'إدارة العملاء – لوحة إدارة إنفوكس',
  'Client Profile & History – INVOX Founder Admin': 'ملف العميل – لوحة إدارة إنفوكس',
  'Contact Messages – INVOX Founder Admin': 'رسائل التواصل – لوحة إدارة إنفوكس',
  'Portfolio Management – INVOX Founder Admin': 'معرض الأعمال – لوحة إدارة إنفوكس',
  'Our Clients Showcase – INVOX Founder Admin': 'شعارات العملاء – لوحة إدارة إنفوكس',
  'Partners Management – INVOX Founder Admin': 'إدارة الشركاء – لوحة إدارة إنفوكس',
  'Founders Management – INVOX Founder Admin': 'إدارة المؤسسين – لوحة إدارة إنفوكس',
  'Hero Section Settings – INVOX Founder Admin': 'الأقسام الرئيسية – لوحة إدارة إنفوكس',
  'Contact Info & Links – INVOX Founder Admin': 'بيانات التواصل والروابط – لوحة إدارة إنفوكس',
  'Founder Notifications – INVOX Founder Admin': 'الإشعارات – لوحة إدارة إنفوكس',
  'Account Settings – INVOX Founder Admin': 'إعدادات الحساب – لوحة إدارة إنفوكس'
};

@Injectable({
  providedIn: 'root'
})
export class LocalizedTitleStrategy extends TitleStrategy {
  private readonly title = inject(Title);
  private readonly loc = inject(LocalizationService);
  private lastEnglishTitle: string | undefined;

  constructor() {
    super();
    effect(() => {
      // Re-apply localized title whenever the user toggles language
      this.loc.currentLang();
      this.applyTitle(this.lastEnglishTitle);
    });
  }

  override updateTitle(routerState: RouterStateSnapshot): void {
    this.lastEnglishTitle = this.buildTitle(routerState);
    this.applyTitle(this.lastEnglishTitle);
  }

  private applyTitle(englishTitle: string | undefined): void {
    if (!englishTitle) return;
    if (this.loc.isRtl()) {
      this.title.setTitle(TITLE_AR_MAP[englishTitle] ?? englishTitle);
    } else {
      this.title.setTitle(englishTitle);
    }
  }
}
