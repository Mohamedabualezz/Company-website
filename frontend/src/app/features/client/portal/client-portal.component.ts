import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ClientAuthService } from '../../../core/services/client-auth.service';
import { ClientPortalService } from '../../../core/services/client-portal.service';
import { LocalizationService } from '../../../core/services/localization.service';
import { SiteContactService } from '../../../core/services/site-contact.service';
import { WebPushService } from '../../../core/services/web-push.service';
import {
  ClientMessage,
  ClientProfile,
  ClientProjectSummary
} from '../../../core/models/client-portal.model';

type PortalTab = 'projects' | 'new' | 'messages' | 'settings';

@Component({
  selector: 'app-client-portal',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './client-portal.component.html',
  styleUrl: './client-portal.component.scss'
})
export class ClientPortalComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  readonly clientAuth = inject(ClientAuthService);
  private readonly portalService = inject(ClientPortalService);
  readonly loc = inject(LocalizationService);
  readonly siteContact = inject(SiteContactService);
  readonly webPush = inject(WebPushService);

  readonly activeTab = signal<PortalTab>('projects');
  readonly profile = signal<ClientProfile | null>(this.clientAuth.currentClient());
  readonly projects = signal<ClientProjectSummary[]>([]);
  readonly messages = signal<ClientMessage[]>([]);

  readonly isLoadingProjects = signal<boolean>(true);
  readonly isLoadingMessages = signal<boolean>(false);
  readonly bannerMessage = signal<{ ar: string; en: string } | string | null>(null);
  readonly errorBanner = signal<{ ar: string; en: string } | string | null>(null);

  // Simplified New Project Request state
  readonly selectedService = signal<string>('corporate-website');
  customServiceText = '';
  projectDetailsInput = '';
  contactPhoneInput = '';
  readonly newProjectError = signal<string | null>(null);
  readonly isSubmittingProject = signal<boolean>(false);

  // Chat Messages state
  msgBody = '';
  readonly linkedProjectRef = signal<{ id: string; ref: string } | null>(null);
  readonly isSendingMessage = signal<boolean>(false);

  // Settings forms
  profileForm!: FormGroup;
  passwordForm!: FormGroup;
  readonly isSavingProfile = signal<boolean>(false);
  readonly isUploadingAvatar = signal<boolean>(false);
  readonly isSavingPassword = signal<boolean>(false);
  readonly settingsNotice = signal<{ ar: string; en: string } | string | null>(null);
  readonly settingsError = signal<{ ar: string; en: string } | string | null>(null);
  readonly pushFeedback = signal<{ type: 'success' | 'error'; text: string } | null>(null);

  readonly unreadCount = computed(() => this.profile()?.unreadMessagesCount ?? 0);

  readonly projectTypes = [
    { value: 'corporate-website', labelEn: 'Web Development', labelAr: 'تطوير تطبيقات ومواقع الويب', descEn: 'Websites & web apps', descAr: 'مواقع وتطبيقات ويب متكاملة' },
    { value: 'mobile-app', labelEn: 'Mobile App Development', labelAr: 'تطوير تطبيقات الهواتف الذكية', descEn: 'iOS & Android apps', descAr: 'تطبيقات iOS و Android' },
    { value: 'ai-solutions', backendValue: 'custom-software', labelEn: 'AI Solutions', labelAr: 'حلول الذكاء الاصطناعي', descEn: 'Smart automation & AI', descAr: 'أتمتة ومساعدون أذكياء' },
    { value: 'saas-platform', labelEn: 'SaaS Development', labelAr: 'تطوير المنصات السحابية SaaS', descEn: 'Multi-tenant cloud apps', descAr: 'منصات سحابية باشتراكات' },
    { value: 'erp-system', labelEn: 'ERP & Business Systems', labelAr: 'أنظمة إدارة المؤسسات (ERP)', descEn: 'POS, accounting & inventory', descAr: 'مبيعات ومخازن ومحاسبة وHR' },
    { value: 'landing-page', labelEn: 'UI/UX & Landing Pages', labelAr: 'تصميم واجهات وتجربة المستخدم', descEn: 'Modern interfaces', descAr: 'تصميم واجهات وصفحات هبوط' },
    { value: 'ecommerce-store', labelEn: 'E-commerce Store', labelAr: 'متجر إلكتروني متكامل', descEn: 'Online store & payments', descAr: 'متاجر وبوابات دفع' },
    { value: 'other', labelEn: 'Other Service', labelAr: 'خدمة أخرى', descEn: 'Write your custom service', descAr: 'اكتب الخدمة التي تحتاجها' }
  ];

  ngOnInit(): void {
    this.siteContact.ensureLoaded();
    this.initForms();

    this.route.queryParamMap.subscribe(params => {
      const tab = params.get('tab');
      if (tab === 'new' || tab === 'messages' || tab === 'settings' || tab === 'projects') {
        this.switchTab(tab);
      }
    });

    this.loadProfile();
    this.loadProjects();
    void this.webPush.initialize();
  }

  private initForms(): void {
    const p = this.profile();
    this.contactPhoneInput = p?.phone || '';

    this.profileForm = this.fb.group({
      fullName: [p?.fullName || '', [Validators.required, Validators.minLength(2), Validators.maxLength(150)]],
      phone: [p?.phone || '', [Validators.required, Validators.pattern(/^[+0-9\s-]{7,20}$/)]],
      companyName: [p?.companyName || '', [Validators.maxLength(150)]]
    });

    this.passwordForm = this.fb.group({
      currentPassword: [''],
      newPassword: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(100)]],
      confirmPassword: ['', [Validators.required]]
    });
  }

  switchTab(tab: PortalTab): void {
    this.activeTab.set(tab);
    this.bannerMessage.set(null);
    this.errorBanner.set(null);
    this.newProjectError.set(null);
    this.settingsNotice.set(null);
    this.settingsError.set(null);

    if (tab === 'messages') {
      this.loadMessages();
    } else if (tab === 'projects') {
      this.loadProjects();
    } else if (tab === 'new') {
      if (!this.contactPhoneInput && this.profile()?.phone) {
        this.contactPhoneInput = this.profile()!.phone;
      }
    }
  }

  loadProfile(): void {
    this.portalService.getProfile().subscribe({
      next: (p) => {
        this.profile.set(p);
        if (!this.contactPhoneInput) {
          this.contactPhoneInput = p.phone || '';
        }
        this.profileForm.patchValue({
          fullName: p.fullName,
          phone: p.phone,
          companyName: p.companyName || ''
        });
      },
      error: () => {}
    });
  }

  loadProjects(): void {
    this.isLoadingProjects.set(true);
    this.portalService.getProjects().subscribe({
      next: (list) => {
        this.projects.set(list);
        this.isLoadingProjects.set(false);
      },
      error: () => {
        this.isLoadingProjects.set(false);
        this.errorBanner.set(this.loc.isRtl() ? 'تعذر تحميل مشاريعك حالياً.' : 'Failed to load your projects.');
      }
    });
  }

  loadMessages(): void {
    this.isLoadingMessages.set(true);
    this.portalService.getMessages().subscribe({
      next: (list) => {
        this.messages.set(list);
        this.isLoadingMessages.set(false);
        const p = this.profile();
        if (p) this.profile.set({ ...p, unreadMessagesCount: 0 });
      },
      error: () => {
        this.isLoadingMessages.set(false);
      }
    });
  }

  selectService(value: string): void {
    this.selectedService.set(value);
    this.newProjectError.set(null);
  }

  submitNewProject(): void {
    this.newProjectError.set(null);
    const chosen = this.projectTypes.find(t => t.value === this.selectedService());
    if (!chosen) return;

    const isOther = chosen.value === 'other';
    const customTitle = this.customServiceText.trim();
    if (isOther && customTitle.length < 3) {
      this.newProjectError.set(
        this.loc.isRtl() ? 'يرجى كتابة اسم أو وصف الخدمة المطلوبة.' : 'Please write the service you need.'
      );
      return;
    }

    const details = this.projectDetailsInput.trim();
    if (details.length < 5) {
      this.newProjectError.set(
        this.loc.isRtl()
          ? 'يرجى كتابة تفاصيل النظام أو المحتوى المطلوب لمشروعك.'
          : 'Please write the details or requirements of your requested system.'
      );
      return;
    }

    const phone = this.contactPhoneInput.trim();
    if (!/^[+0-9\s-]{7,20}$/.test(phone)) {
      this.newProjectError.set(
        this.loc.isRtl() ? 'يرجى إدخال رقم تواصل صحيح (7 أرقام على الأقل).' : 'Please enter a valid contact phone number.'
      );
      return;
    }

    this.isSubmittingProject.set(true);
    const serviceLabel = this.loc.isRtl() ? chosen.labelAr : chosen.labelEn;

    this.portalService.createProjectRequest({
      projectType: chosen.backendValue || chosen.value,
      projectScope: isOther ? customTitle : serviceLabel,
      customServiceTitle: isOther ? customTitle : null,
      complexity: 'Intermediate',
      projectDescription: details,
      phone
    }).subscribe({
      next: () => {
        this.isSubmittingProject.set(false);
        this.customServiceText = '';
        this.projectDetailsInput = '';
        this.selectedService.set('corporate-website');
        this.activeTab.set('projects');
        this.bannerMessage.set({
          ar: 'تم استلام طلب مشروعك بنجاح.',
          en: 'Project request submitted successfully.'
        });
        this.loadProjects();
      },
      error: (err) => {
        this.isSubmittingProject.set(false);
        this.newProjectError.set(
          err.error?.message || (this.loc.isRtl() ? 'تعذر إرسال الطلب.' : 'Failed to submit project request.')
        );
      }
    });
  }

  resolveText(val: { ar: string; en: string } | string | null): string {
    if (!val) return '';
    if (typeof val === 'string') return val;
    return this.loc.isRtl() ? val.ar : val.en;
  }

  openMessageAboutProject(project: ClientProjectSummary): void {
    const label = this.formatProjectType(project.projectType);
    const refLabel = project.referenceNumber ? `${label} (${project.referenceNumber})` : label;
    this.linkedProjectRef.set({ id: project.id, ref: refLabel });
    this.switchTab('messages');
  }

  clearLinkedProject(): void {
    this.linkedProjectRef.set(null);
  }

  sendMessage(): void {
    const body = this.msgBody.trim();
    if (body.length < 2 || this.isSendingMessage()) return;

    this.isSendingMessage.set(true);
    this.errorBanner.set(null);

    const linked = this.linkedProjectRef();
    this.portalService.sendMessage({
      subject: linked
        ? (this.loc.isRtl() ? `بخصوص ${linked.ref}` : `Regarding ${linked.ref}`)
        : null,
      body,
      projectRequestId: linked ? linked.id : null
    }).subscribe({
      next: (created) => {
        this.isSendingMessage.set(false);
        this.msgBody = '';
        this.linkedProjectRef.set(null);
        this.messages.update(list => [...list, created]);
      },
      error: (err) => {
        this.isSendingMessage.set(false);
        this.errorBanner.set(err.error?.message || (this.loc.isRtl() ? 'تعذر إرسال الرسالة.' : 'Failed to send message.'));
      }
    });
  }

  onAvatarSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;
    const file = input.files[0];
    input.value = '';

    this.isUploadingAvatar.set(true);
    this.settingsError.set(null);
    this.settingsNotice.set(null);

    this.portalService.uploadAvatar(file).subscribe({
      next: (res) => {
        this.isUploadingAvatar.set(false);
        const p = this.profile();
        if (p) this.profile.set({ ...p, avatarUrl: res.avatarUrl });
        this.settingsNotice.set({ ar: 'تم تحديث الصورة الشخصية بنجاح.', en: 'Profile photo updated.' });
      },
      error: (err) => {
        this.isUploadingAvatar.set(false);
        this.settingsError.set(err.error?.message || (this.loc.isRtl() ? 'تعذر رفع الصورة.' : 'Failed to upload image.'));
      }
    });
  }

  removeAvatar(): void {
    this.isUploadingAvatar.set(true);
    this.settingsError.set(null);

    this.portalService.removeAvatar().subscribe({
      next: () => {
        this.isUploadingAvatar.set(false);
        const p = this.profile();
        if (p) this.profile.set({ ...p, avatarUrl: null });
        this.settingsNotice.set({ ar: 'تمت إزالة الصورة الشخصية.', en: 'Profile photo removed.' });
      },
      error: () => {
        this.isUploadingAvatar.set(false);
      }
    });
  }

  saveProfile(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    this.isSavingProfile.set(true);
    this.settingsNotice.set(null);
    this.settingsError.set(null);

    const val = this.profileForm.value;
    this.portalService.updateProfile({
      fullName: val.fullName.trim(),
      phone: val.phone.trim(),
      companyName: val.companyName?.trim() || null
    }).subscribe({
      next: (updated) => {
        this.isSavingProfile.set(false);
        this.profile.set(updated);
        this.contactPhoneInput = updated.phone;
        this.settingsNotice.set({ ar: 'تم حفظ بياناتك بنجاح.', en: 'Profile details updated.' });
      },
      error: (err) => {
        this.isSavingProfile.set(false);
        this.settingsError.set(err.error?.message || (this.loc.isRtl() ? 'تعذر حفظ التعديلات.' : 'Failed to update profile.'));
      }
    });
  }

  savePassword(): void {
    if (this.passwordForm.invalid) {
      this.passwordForm.markAllAsTouched();
      return;
    }

    const { currentPassword, newPassword, confirmPassword } = this.passwordForm.value;
    if (newPassword !== confirmPassword) {
      this.settingsError.set(this.loc.isRtl() ? 'كلمة المرور الجديدة وتأكيدها غير متطابقين.' : 'Passwords do not match.');
      return;
    }

    if (this.profile()?.hasPassword && !currentPassword) {
      this.settingsError.set(this.loc.isRtl() ? 'يرجى إدخال كلمة المرور الحالية.' : 'Current password is required.');
      return;
    }

    this.isSavingPassword.set(true);
    this.settingsNotice.set(null);
    this.settingsError.set(null);

    this.clientAuth.changePassword({
      currentPassword: currentPassword || undefined,
      newPassword
    }).subscribe({
      next: (res) => {
        this.isSavingPassword.set(false);
        this.passwordForm.reset();
        const p = this.profile();
        if (p) this.profile.set({ ...p, hasPassword: res.hasPassword });
        this.settingsNotice.set({ ar: 'تم تحديث كلمة المرور بنجاح.', en: 'Password updated successfully.' });
      },
      error: (err) => {
        this.isSavingPassword.set(false);
        this.settingsError.set(err.error?.message || (this.loc.isRtl() ? 'تعذر تغيير كلمة المرور.' : 'Failed to change password.'));
      }
    });
  }

  async enablePush(): Promise<void> {
    this.pushFeedback.set(null);
    const ok = await this.webPush.subscribe();
    if (ok) {
      this.pushFeedback.set({
        type: 'success',
        text: this.loc.isRtl()
          ? 'تم تفعيل إشعارات المتصفح على هذا الجهاز بنجاح.'
          : 'Browser notifications enabled on this device.'
      });
    } else {
      this.pushFeedback.set({ type: 'error', text: this.resolvePushError() });
    }
  }

  async disablePush(): Promise<void> {
    this.pushFeedback.set(null);
    const ok = await this.webPush.unsubscribe();
    if (ok) {
      this.pushFeedback.set({
        type: 'success',
        text: this.loc.isRtl()
          ? 'تم إيقاف إشعارات المتصفح على هذا الجهاز.'
          : 'Browser notifications disabled on this device.'
      });
    } else {
      this.pushFeedback.set({ type: 'error', text: this.resolvePushError() });
    }
  }

  async testPush(): Promise<void> {
    this.pushFeedback.set(null);
    const delivered = await this.webPush.sendTest();
    if (delivered > 0) {
      this.pushFeedback.set({
        type: 'success',
        text: this.loc.isRtl()
          ? 'تم إرسال الإشعار التجريبي.'
          : 'Test notification sent.'
      });
    } else {
      this.pushFeedback.set({
        type: 'error',
        text: this.loc.isRtl()
          ? 'تعذر إرسال الإشعار التجريبي.'
          : 'Could not send test notification.'
      });
    }
  }

  private resolvePushError(): string {
    const isAr = this.loc.isRtl();
    switch (this.webPush.errorKey()) {
      case 'unsupported':
        return isAr ? 'هذا المتصفح لا يدعم إشعارات الويب.' : 'This browser does not support Web Push notifications.';
      case 'notConfigured':
        return isAr ? 'إشعارات المتصفح غير مُعدّة على السيرفر بعد.' : 'Browser notifications are not configured on the server yet.';
      case 'denied':
        return isAr
          ? 'الإشعارات محظورة من إعدادات المتصفح — يرجى السماح بها لهذا الموقع.'
          : 'Notifications are blocked in your browser settings. Please allow them for this site.';
      default:
        return isAr
          ? 'تعذر تحديث إعدادات الإشعارات. حاول مرة أخرى.'
          : 'Could not update notification settings. Please try again.';
    }
  }

  logout(): void {
    void this.webPush.unsubscribeSilently().finally(() => {
      this.clientAuth.logout(false);
      this.router.navigate(['/']);
    });
  }

  formatProjectType(type: string): string {
    const normalized = (type || '').trim().toLowerCase();
    const aliasMap: Record<string, string> = {
      'web application': 'corporate-website',
      'web-app': 'corporate-website',
      'web': 'corporate-website',
      'mobile application': 'mobile-app',
      'mobile': 'mobile-app',
      'saas platform': 'saas-platform',
      'saas': 'saas-platform',
      'erp system': 'erp-system',
      'erp': 'erp-system',
      'ai solution': 'custom-software',
      'ai': 'custom-software'
    };
    const lookupKey = aliasMap[normalized] || normalized;
    const match = this.projectTypes.find(t => (t.backendValue || t.value) === lookupKey);
    if (!match) return type;
    return this.loc.isRtl() ? match.labelAr : match.labelEn;
  }

  formatDate(dateIso: string | null | undefined): string {
    if (!dateIso) return '';
    try {
      const date = new Date(dateIso);
      if (isNaN(date.getTime())) return String(dateIso);
      return new Intl.DateTimeFormat(this.loc.isRtl() ? 'ar-EG' : 'en-US', {
        year: 'numeric',
        month: 'short',
        day: 'numeric'
      }).format(date);
    } catch {
      return String(dateIso);
    }
  }

  formatStatusLabel(status: string): string {
    const ar: Record<string, string> = {
      New: 'تم الاستلام',
      InReview: 'قيد المراجعة',
      Contacted: 'تم التواصل',
      InProgress: 'قيد التنفيذ',
      Completed: 'مكتمل',
      Archived: 'مؤرشف'
    };
    const en: Record<string, string> = {
      New: 'Received',
      InReview: 'In Review',
      Contacted: 'Contacted',
      InProgress: 'In Progress',
      Completed: 'Completed',
      Archived: 'Archived'
    };
    return (this.loc.isRtl() ? ar : en)[status] || status;
  }

  getStageIndex(status: string): number {
    switch (status) {
      case 'New': return 1;
      case 'InReview': return 2;
      case 'Contacted': return 3;
      case 'InProgress': return 4;
      case 'Completed': return 5;
      default: return 0;
    }
  }
}
