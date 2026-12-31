import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AdminClientsService } from '../../../../core/services/admin-clients.service';
import { AdminI18nService } from '../../../../core/services/admin-i18n.service';
import { AdminClientDetail, AdminClientListItem } from '../../../../core/models/admin.model';

@Component({
  selector: 'app-client-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './client-detail.component.html',
  styleUrl: './client-detail.component.scss'
})
export class ClientDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly clientsService = inject(AdminClientsService);
  readonly i18n = inject(AdminI18nService);

  readonly client = signal<AdminClientDetail | null>(null);
  readonly duplicatePhoneClients = signal<AdminClientListItem[]>([]);
  readonly isLoading = signal<boolean>(true);
  readonly errorMessage = signal<string | null>(null);
  readonly actionSuccessMessage = signal<string | null>(null);
  readonly activeTab = signal<'messages' | 'requests' | 'notes'>('messages');

  // Note form state
  newNoteContent = '';
  readonly isAddingNote = signal<boolean>(false);
  readonly noteSuccessMessage = signal<string | null>(null);
  readonly noteErrorMessage = signal<string | null>(null);

  // Client Portal Reply state
  replySubject = '';
  replyBody = '';
  readonly isSendingReply = signal<boolean>(false);
  readonly replySuccessMessage = signal<string | null>(null);
  readonly replyErrorMessage = signal<string | null>(null);

  // Edit modal state
  readonly isEditModalOpen = signal<boolean>(false);
  readonly isSavingEdit = signal<boolean>(false);
  readonly editError = signal<string | null>(null);
  editFullName = '';
  editPhone = '';
  editCompanyName = '';

  // Delete / Merge state
  readonly isDeleteModalOpen = signal<boolean>(false);
  readonly isDeleting = signal<boolean>(false);
  readonly isMerging = signal<boolean>(false);

  // Custom Email Modal state (sends branded email AND saves into portal conversation)
  readonly isEmailModalOpen = signal<boolean>(false);
  readonly isSendingEmail = signal<boolean>(false);
  readonly customEmailError = signal<string | null>(null);
  customEmailSubject = '';
  customEmailBody = '';
  customEmailLang: 'ar' | 'en' = 'ar';

  private clientId: string | null = null;

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      this.clientId = params.get('id');
      this.actionSuccessMessage.set(null);
      this.noteSuccessMessage.set(null);
      this.noteErrorMessage.set(null);
      this.replySuccessMessage.set(null);
      this.replyErrorMessage.set(null);
      this.newNoteContent = '';
      this.replySubject = '';
      this.replyBody = '';
      if (this.clientId) {
        this.loadClient(this.clientId);
      } else {
        this.errorMessage.set(this.i18n.isRtl() ? 'معرّف العميل مش صحيح.' : 'Invalid client ID.');
        this.isLoading.set(false);
      }
    });
  }

  loadClient(id: string): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.clientsService.getClientById(id).subscribe({
      next: (detail) => {
        this.client.set(detail);
        const hasMessages = (detail.messages?.length ?? 0) > 0;
        const hasRequests = (detail.requests?.length ?? 0) > 0;
        this.activeTab.set(hasMessages ? 'messages' : (hasRequests ? 'requests' : 'messages'));
        this.isLoading.set(false);
        this.findDuplicatePhoneClients(detail);
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set(
          this.i18n.isRtl()
            ? 'معرفناش نحمّل بيانات العميل، ممكن يكون اتحذف.'
            : 'Failed to load client details. The client may not exist.'
        );
      }
    });
  }

  private findDuplicatePhoneClients(detail: AdminClientDetail): void {
    const targetNorm = this.normalizePhone(detail.phone);
    if (targetNorm.length < 7) {
      this.duplicatePhoneClients.set([]);
      return;
    }

    this.clientsService.getClients({ page: 1, pageSize: 50 }).subscribe({
      next: (res) => {
        const matches = res.items.filter(
          c => c.id !== detail.id && this.normalizePhone(c.phone) === targetNorm
        );
        this.duplicatePhoneClients.set(matches);
      },
      error: () => {
        this.duplicatePhoneClients.set([]);
      }
    });
  }

  normalizePhone(phone?: string | null): string {
    if (!phone) return '';
    let digits = phone.replace(/\D/g, '');
    if (digits.startsWith('00') && digits.length > 9) {
      digits = digits.slice(2);
    }
    if (digits.length === 11 && digits.startsWith('01')) {
      digits = '20' + digits.slice(1);
    }
    return digits;
  }

  getWhatsAppUrl(phone?: string | null): string | null {
    const norm = this.normalizePhone(phone);
    return norm.length >= 7 ? `https://wa.me/${norm}` : null;
  }

  openEditModal(): void {
    const c = this.client();
    if (!c) return;
    this.editFullName = c.fullName;
    this.editPhone = c.phone;
    this.editCompanyName = c.companyName || '';
    this.editError.set(null);
    this.isEditModalOpen.set(true);
  }

  closeEditModal(): void {
    this.isEditModalOpen.set(false);
    this.editError.set(null);
  }

  saveEdit(): void {
    if (!this.clientId || this.isSavingEdit()) return;
    const fullName = this.editFullName.trim();
    const phone = this.editPhone.trim();
    if (fullName.length < 2) {
      this.editError.set(this.i18n.isRtl() ? 'الاسم الكامل لازم يكون حرفين على الأقل.' : 'Full name must be at least 2 characters.');
      return;
    }
    if (phone.length < 7) {
      this.editError.set(this.i18n.isRtl() ? 'اكتب رقم موبايل صحيح.' : 'Please enter a valid phone number.');
      return;
    }

    this.isSavingEdit.set(true);
    this.editError.set(null);

    this.clientsService.updateClient(this.clientId, {
      fullName,
      phone,
      companyName: this.editCompanyName.trim() || null
    }).subscribe({
      next: (updated) => {
        this.isSavingEdit.set(false);
        this.isEditModalOpen.set(false);
        this.client.set(updated);
        this.actionSuccessMessage.set(this.i18n.isRtl() ? 'تم تحديث بيانات العميل.' : 'Client details updated.');
        this.findDuplicatePhoneClients(updated);
      },
      error: (err) => {
        this.isSavingEdit.set(false);
        this.editError.set(err.error?.message || (this.i18n.isRtl() ? 'معرفناش نحدّث بيانات العميل.' : 'Failed to update client details.'));
      }
    });
  }

  mergeIntoCurrent(sourceClient: AdminClientListItem): void {
    if (!this.clientId || this.isMerging()) return;
    const confirmMsg = this.i18n.isRtl()
      ? `متأكد إنك عايز تدمج حساب "${sourceClient.fullName}" جوه الحساب ده؟ كل الطلبات والرسايل والملاحظات هتتنقل والحساب المكرر هيتحذف.`
      : `Merge "${sourceClient.fullName}" into this client profile? Requests, portal messages, and notes will be moved and the duplicate profile removed.`;
    if (!window.confirm(confirmMsg)) {
      return;
    }
    this.isMerging.set(true);
    this.errorMessage.set(null);
    this.actionSuccessMessage.set(null);

    this.clientsService.mergeClients(sourceClient.id, this.clientId).subscribe({
      next: (updated) => {
        this.isMerging.set(false);
        this.client.set(updated);
        this.actionSuccessMessage.set(
          this.i18n.isRtl()
            ? `تم دمج "${sourceClient.fullName}" جوه الحساب ده بنجاح.`
            : `Merged "${sourceClient.fullName}" into this client profile.`
        );
        this.findDuplicatePhoneClients(updated);
      },
      error: (err) => {
        this.isMerging.set(false);
        this.errorMessage.set(err.error?.message || (this.i18n.isRtl() ? 'معرفناش ندمج العميل المكرر.' : 'Failed to merge duplicate client.'));
      }
    });
  }

  openDeleteModal(): void {
    this.isDeleteModalOpen.set(true);
  }

  openEmailModal(): void {
    this.customEmailSubject = '';
    this.customEmailBody = '';
    this.customEmailLang = this.i18n.isRtl() ? 'ar' : 'en';
    this.customEmailError.set(null);
    this.isEmailModalOpen.set(true);
  }

  closeEmailModal(): void {
    if (this.isSendingEmail()) {
      return;
    }
    this.isEmailModalOpen.set(false);
    this.customEmailError.set(null);
  }

  sendCustomEmail(): void {
    if (!this.clientId || this.isSendingEmail()) {
      return;
    }
    const subject = this.customEmailSubject.trim();
    const body = this.customEmailBody.trim();
    if (!subject) {
      this.customEmailError.set(this.i18n.isRtl() ? 'يرجى كتابة موضوع الرسالة.' : 'Please enter an email subject.');
      return;
    }
    if (!body) {
      this.customEmailError.set(this.i18n.isRtl() ? 'يرجى كتابة محتوى الرسالة.' : 'Please enter the email message body.');
      return;
    }

    this.isSendingEmail.set(true);
    this.customEmailError.set(null);
    this.actionSuccessMessage.set(null);

    this.clientsService.sendEmailToClient(this.clientId, {
      subject,
      body,
      language: this.customEmailLang
    }).subscribe({
      next: (res) => {
        this.isSendingEmail.set(false);

        const current = this.client();
        if (current && res.clientMessage) {
          this.client.set({
            ...current,
            messages: [...(current.messages || []), res.clientMessage]
          });
          this.activeTab.set('messages');
        }

        if (res.emailSent) {
          this.isEmailModalOpen.set(false);
          this.customEmailSubject = '';
          this.customEmailBody = '';
          this.actionSuccessMessage.set(res.message);
        } else {
          this.customEmailError.set(res.errorMessage ? `${res.message} (${res.errorMessage})` : res.message);
        }
      },
      error: (err) => {
        this.isSendingEmail.set(false);
        this.customEmailError.set(
          err.error?.message ||
          (this.i18n.isRtl() ? 'تعذر إرسال الإيميل للعميل.' : 'Failed to send email to client.')
        );
      }
    });
  }

  closeDeleteModal(): void {
    this.isDeleteModalOpen.set(false);
  }

  confirmDeleteClient(): void {
    if (!this.clientId || this.isDeleting()) return;
    this.isDeleting.set(true);

    this.clientsService.deleteClient(this.clientId).subscribe({
      next: () => {
        this.isDeleting.set(false);
        this.isDeleteModalOpen.set(false);
        this.router.navigate(['/admin/clients']);
      },
      error: (err) => {
        this.isDeleting.set(false);
        this.isDeleteModalOpen.set(false);
        this.errorMessage.set(err.error?.message || (this.i18n.isRtl() ? 'معرفناش نحذف العميل.' : 'Failed to delete client.'));
      }
    });
  }

  submitNote(): void {
    const content = this.newNoteContent.trim();
    if (!content || !this.clientId || this.isAddingNote()) {
      return;
    }

    this.isAddingNote.set(true);
    this.noteSuccessMessage.set(null);
    this.noteErrorMessage.set(null);

    this.clientsService.addNote(this.clientId, content).subscribe({
      next: (newNote) => {
        this.isAddingNote.set(false);
        this.newNoteContent = '';
        this.noteSuccessMessage.set(this.i18n.isRtl() ? 'تم حفظ الملاحظة الداخلية بنجاح.' : 'Internal note saved successfully.');

        const current = this.client();
        if (current) {
          this.client.set({
            ...current,
            notes: [newNote, ...current.notes]
          });
        }
      },
      error: (err) => {
        this.isAddingNote.set(false);
        this.noteErrorMessage.set(err.error?.message || (this.i18n.isRtl() ? 'معرفناش نضيف الملاحظة الداخلية.' : 'Failed to add internal note.'));
      }
    });
  }

  openRequestDetails(requestId: string): void {
    this.router.navigate(['/admin/project-requests', requestId]);
  }

  sendReplyToClient(): void {
    const body = this.replyBody.trim();
    if (!body || !this.clientId || this.isSendingReply()) {
      return;
    }

    this.isSendingReply.set(true);
    this.replySuccessMessage.set(null);
    this.replyErrorMessage.set(null);

    this.clientsService.replyToClient(this.clientId, body, this.replySubject.trim() || null).subscribe({
      next: (msg) => {
        this.isSendingReply.set(false);
        this.replyBody = '';
        this.replySubject = '';
        this.replySuccessMessage.set(this.i18n.isRtl() ? 'تم إرسال الرد لبوابة العميل.' : 'Reply sent to client portal.');

        const current = this.client();
        if (current) {
          this.client.set({
            ...current,
            messages: [...(current.messages || []), msg]
          });
        }
      },
      error: (err) => {
        this.isSendingReply.set(false);
        this.replyErrorMessage.set(err.error?.message || (this.i18n.isRtl() ? 'معرفناش نبعت الرد للعميل.' : 'Failed to send reply.'));
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/admin/clients']);
  }

  setTab(tab: 'messages' | 'requests' | 'notes'): void {
    this.activeTab.set(tab);
  }

  formatProjectType(type: string): string {
    return this.i18n.projectTypeLabel(type);
  }
}
