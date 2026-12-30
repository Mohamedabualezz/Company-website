import { Injectable, inject, computed } from '@angular/core';
import { LocalizationService } from './localization.service';

export interface AdminStrings {
  // Shell & Sidebar
  brandTag: string;
  navSection: string;
  navOverview: string;
  navProjectRequests: string;
  navClients: string;
  navContactMessages: string;
  navPortfolio: string;
  navShowcaseClients: string;
  navPartners: string;
  navFounders: string;
  navHeroSettings: string;
  navContactInfo: string;
  navNotifications: string;
  navSettings: string;
  topbarTitle: string;
  founderRole: string;
  signOut: string;
  publicWebsite: string;
  statusConnected: string;
  statusConnecting: string;
  statusReconnecting: string;
  statusOffline: string;
  toggleSidebar: string;
  openMenu: string;
  closeMenu: string;
  switchToLight: string;
  switchToDark: string;
  switchLangLabel: string;
  logoutTitle: string;
  logoutText: string;
  cancel: string;
  dismiss: string;

  // Common Actions & States
  refresh: string;
  tryAgain: string;
  save: string;
  saving: string;
  delete: string;
  deleting: string;
  edit: string;
  create: string;
  close: string;
  view: string;
  previous: string;
  next: string;
  pageOf: string;
  all: string;
  loading: string;
  errorUnauthorized: string;
  errorGeneric: string;
  actions: string;
  status: string;
  date: string;
  email: string;
  phone: string;
  company: string;
  search: string;
  published: string;
  draft: string;
  featured: string;
  publish: string;
  unpublish: string;
  reloadSaved: string;

  // Overview
  overviewTitle: string;
  overviewSubtitle: string;
  kpiTotalRequests: string;
  kpiPendingReview: string;
  kpiTotalInquiries: string;
  kpiUnreadMessages: string;
  kpiLiveCaseStudies: string;
  kpiUnreadAlerts: string;
  metaNew: string;
  metaAwaitingReview: string;
  metaInReview: string;
  metaUnread: string;
  linkViewMessages: string;
  linkManagePortfolio: string;
  linkNotificationsCenter: string;
  recentRequestsTitle: string;
  recentRequestsSub: string;
  viewAllRequests: string;
  emptyRequests: string;
  recentMessagesTitle: string;
  recentMessagesSub: string;
  viewAllMessages: string;
  emptyMessages: string;
  colClient: string;
  colTypeScope: string;
  colSender: string;
  colSubject: string;

  // Contact Info
  contactInfoTitle: string;
  contactInfoSubtitle: string;
  contactInfoDirectSection: string;
  contactInfoSocialSection: string;
  contactInfoEmailLabel: string;
  contactInfoPhoneLabel: string;
  contactInfoHoursArLabel: string;
  contactInfoHoursEnLabel: string;
  contactInfoWhatsappLabel: string;
  contactInfoFacebookLabel: string;
  contactInfoInstagramLabel: string;
  contactInfoOptionalHint: string;
  contactInfoLastUpdated: string;
  contactInfoSaveBtn: string;
  contactInfoSavedSuccess: string;
  contactInfoLoadError: string;
  contactInfoSaveError: string;
  contactInfoUrlInvalid: string;
  contactInfoRequiredError: string;
  contactInfoEmailError: string;

  // Hero Settings
  heroSettingsTitle: string;
  heroSettingsSubtitle: string;
  heroSettingsPreviewTitle: string;
  heroSettingsPreviewDesc: string;
  heroSettingsBgSection: string;
  heroSettingsBgUrlLabel: string;
  heroSettingsUploadBg: string;
  heroSettingsResetBg: string;
  heroSettingsBgHint: string;
  heroSettingsVideoUrlLabel: string;
  heroSettingsUploadVideo: string;
  heroSettingsClearVideo: string;
  heroSettingsVideoHint: string;
  heroSettingsVideoFileError: string;
  heroSettingsOverlayLabel: string;
  heroSettingsOverlayHint: string;
  heroSettingsArSection: string;
  heroSettingsEnSection: string;
  heroSettingsEyebrowLabel: string;
  heroSettingsMainTitleLabel: string;
  heroSettingsSubtitleLabel: string;
  heroSettingsPrimaryCtaLabel: string;
  heroSettingsSecondaryCtaLabel: string;
  heroSettingsHighlightsLabel: string;
  heroSettingsSaveBtn: string;
  heroSettingsResetTexts: string;
  heroSettingsSavedSuccess: string;
  heroSettingsLoadError: string;
  heroSettingsSaveError: string;
  heroSettingsFileError: string;

  // Founders Management
  foundersTitle: string;
  foundersSubtitle: string;
  foundersAddBtn: string;
  foundersEmpty: string;
  foundersEditTitle: string;
  foundersCreateTitle: string;
  foundersUploadPhoto: string;
  foundersPhotoUrlPlaceholder: string;
  foundersPhotoError: string;
  foundersNameAr: string;
  foundersNameEn: string;
  foundersRoleAr: string;
  foundersRoleEn: string;
  foundersEducationLabel: string;
  foundersEducationAr: string;
  foundersEducationEn: string;
  foundersBioAr: string;
  foundersBioEn: string;
  foundersPortfolioUrl: string;
  foundersDeleteTitle: string;
  foundersDeleteText: string;
  foundersValidationError: string;
  foundersSaveError: string;

  // Notifications
  notificationsTitle: string;
  notificationsSubtitle: string;
  markAllRead: string;
  tabAll: string;
  tabUnreadOnly: string;
  emptyNotifications: string;
  emptyUnreadNotifications: string;
  markAsRead: string;
  markAsUnread: string;
  viewRecord: string;
  typeProjectRequest: string;
  typeContactMessage: string;
  typeSystem: string;
  readLabel: string;
  unreadLabel: string;
  pushTitle: string;
  pushSubtitle: string;
  pushEnabled: string;
  pushDisabled: string;
  pushBlocked: string;
  pushUnsupported: string;
  pushNotConfigured: string;
  pushEnableBtn: string;
  pushDisableBtn: string;
  pushTestBtn: string;
  pushTestSent: string;
  pushTestFailed: string;
  pushEnabledSuccess: string;
  pushDisabledSuccess: string;
  pushErrorGeneric: string;

  // Project Requests
  requestsTitle: string;
  requestsSubtitle: string;
  requestsSearchPlaceholder: string;
  requestsEmpty: string;
  requestsDetails: string;
  requestsClientProfile: string;
  requestsReturningBadge: string;
  requestsOpenDetail: string;
  requestsUpdateStatus: string;
  requestsInternalNotes: string;
  requestsScopeFeatures: string;
  requestsDescription: string;
  requestsBack: string;
  requestsComplexity: string;
  requestsReference: string;

  // Contact Messages
  messagesTitle: string;
  messagesSubtitle: string;
  messagesSearchPlaceholder: string;
  messagesEmpty: string;
  messagesReplyEmail: string;
  messagesMessageBody: string;
  messagesSenderInfo: string;
  messagesMarkReplied: string;
  messagesMarkRead: string;
  messagesArchive: string;

  // Clients
  clientsTitle: string;
  clientsSubtitle: string;
  clientsSearchPlaceholder: string;
  clientsEmpty: string;
  clientsNewClient: string;
  clientsReturningClient: string;
  clientsTotalRequests: string;
  clientsUnreadMsgs: string;
  clientsLastActivity: string;
  clientsDuplicateBadge: string;
  clientsEditProfile: string;
  clientsDeleteProfile: string;
  clientsMergeBtn: string;
  clientsMergeConfirmTitle: string;
  clientsMergeConfirmText: string;
  clientsDeleteConfirmTitle: string;
  clientsDeleteConfirmText: string;
  clientsTabRequests: string;
  clientsTabMessages: string;
  clientsTabNotes: string;
  clientsAddNotePlaceholder: string;
  clientsSaveNote: string;
  clientsReplyPlaceholder: string;
  clientsReplySubjectPlaceholder: string;
  clientsSendReply: string;
  clientsBack: string;
  clientsFullName: string;

  // Portfolio
  portfolioTitle: string;
  portfolioSubtitle: string;
  portfolioAddBtn: string;
  portfolioSearchPlaceholder: string;
  portfolioEmpty: string;
  portfolioEditTitle: string;
  portfolioCreateTitle: string;
  portfolioFieldTitle: string;
  portfolioFieldSlug: string;
  portfolioFieldCategory: string;
  portfolioFieldOrder: string;
  portfolioFieldShortDesc: string;
  portfolioFieldDesc: string;
  portfolioFieldTech: string;
  portfolioFieldThumbnail: string;
  portfolioFieldLiveUrl: string;
  portfolioFieldFeatured: string;
  portfolioFieldPublished: string;
  portfolioUploadImage: string;
  portfolioUploading: string;
  portfolioDeleteTitle: string;
  portfolioDeleteText: string;

  // Showcase Clients
  showcaseTitle: string;
  showcaseSubtitle: string;
  showcaseAddBtn: string;
  showcaseEmpty: string;
  showcaseEditTitle: string;
  showcaseCreateTitle: string;
  showcaseFieldName: string;
  showcaseFieldDesc: string;
  showcaseFieldLogo: string;
  showcaseFieldWebsite: string;
  showcaseFieldOrder: string;
  showcaseFieldPublished: string;
  showcaseUploadLogo: string;
  showcaseDeleteTitle: string;
  showcaseDeleteText: string;
  showcaseFileError: string;

  // Partners
  partnersTitle: string;
  partnersSubtitle: string;
  partnersAddBtn: string;
  partnersEmpty: string;
  partnersEditTitle: string;
  partnersCreateTitle: string;
  partnersFieldName: string;
  partnersFieldTagAr: string;
  partnersFieldTagEn: string;
  partnersFieldDesc: string;
  partnersFieldLogo: string;
  partnersFieldOrder: string;
  partnersFieldPublished: string;
  partnersUploadLogo: string;
  partnersDeleteTitle: string;
  partnersDeleteText: string;

  // Account Settings
  settingsTitle: string;
  settingsSubtitle: string;
  settingsProfileTitle: string;
  settingsFullName: string;
  settingsSaveName: string;
  settingsEmailTitle: string;
  settingsNewEmail: string;
  settingsCurrentPassword: string;
  settingsUpdateEmail: string;
  settingsPasswordTitle: string;
  settingsNewPassword: string;
  settingsConfirmPassword: string;
  settingsUpdatePassword: string;
  settingsRequired: string;
  settingsMinPassword: string;
  settingsPasswordMismatch: string;

  // Login
  loginTitle: string;
  loginSubtitle: string;
  loginEmailLabel: string;
  loginPasswordLabel: string;
  loginSubmit: string;
  loginSubmitting: string;
  loginBackHome: string;
  loginInvalidEmail: string;
  loginPasswordRequired: string;
  loginPasswordMin: string;
}

const EN_STRINGS: AdminStrings = {
  brandTag: 'FOUNDER ADMIN',
  navSection: 'MANAGEMENT',
  navOverview: 'Overview',
  navProjectRequests: 'Project Requests',
  navClients: 'Clients',
  navContactMessages: 'Contact Messages',
  navPortfolio: 'Portfolio Projects',
  navShowcaseClients: 'Our Clients (Public)',
  navPartners: 'Our Partners',
  navFounders: 'Founders',
  navHeroSettings: 'Homepage Sections',
  navContactInfo: 'Contact Info & Links',
  navNotifications: 'Notifications',
  navSettings: 'Settings',
  topbarTitle: 'Executive Control Center',
  founderRole: 'Founder Administrator',
  signOut: 'Sign Out',
  publicWebsite: 'Public Website',
  statusConnected: 'Real-Time Active',
  statusConnecting: 'Connecting...',
  statusReconnecting: 'Reconnecting...',
  statusOffline: 'Offline',
  toggleSidebar: 'Toggle Sidebar',
  openMenu: 'Open Navigation Menu',
  closeMenu: 'Close Sidebar',
  switchToLight: 'Switch to Light Mode',
  switchToDark: 'Switch to Dark Mode',
  switchLangLabel: 'عربي',
  logoutTitle: 'Sign Out Confirmation',
  logoutText: 'Are you sure you want to end your administrative session? You will be returned to the homepage.',
  cancel: 'Cancel',
  dismiss: 'Dismiss',

  refresh: 'Refresh',
  tryAgain: 'Try Again',
  save: 'Save Changes',
  saving: 'Saving...',
  delete: 'Delete',
  deleting: 'Deleting...',
  edit: 'Edit',
  create: 'Create',
  close: 'Close',
  view: 'View',
  previous: 'Previous',
  next: 'Next',
  pageOf: 'Page',
  all: 'All',
  loading: 'Loading...',
  errorUnauthorized: 'Session expired. Please sign in again.',
  errorGeneric: 'Unable to load data from server. Please retry.',
  actions: 'Actions',
  status: 'Status',
  date: 'Date',
  email: 'Email',
  phone: 'Phone',
  company: 'Company',
  search: 'Search',
  published: 'Published',
  draft: 'Draft',
  featured: 'Featured',
  publish: 'Publish',
  unpublish: 'Unpublish',
  reloadSaved: 'Reload Saved',

  overviewTitle: 'Executive Operations Overview',
  overviewSubtitle: 'Live pipeline statistics and recent client activity',
  kpiTotalRequests: 'Project Requests',
  kpiPendingReview: 'Pending Review',
  kpiTotalInquiries: 'Total Inquiries',
  kpiUnreadMessages: 'Unread Messages',
  kpiLiveCaseStudies: 'Live Case Studies',
  kpiUnreadAlerts: 'Unread Alerts',
  metaNew: 'New',
  metaAwaitingReview: 'awaiting review',
  metaInReview: 'In Review',
  metaUnread: 'Unread',
  linkViewMessages: 'View Messages',
  linkManagePortfolio: 'Manage Portfolio',
  linkNotificationsCenter: 'Notifications Center',
  recentRequestsTitle: 'Recent Project Requests',
  recentRequestsSub: 'Latest inbound project specifications',
  viewAllRequests: 'View All Requests',
  emptyRequests: 'No project requests yet.',
  recentMessagesTitle: 'Recent Contact Inquiries',
  recentMessagesSub: 'Latest messages from the contact form',
  viewAllMessages: 'View All Messages',
  emptyMessages: 'No contact inquiries yet.',
  colClient: 'Client',
  colTypeScope: 'Type & Scope',
  colSender: 'Sender',
  colSubject: 'Subject',

  contactInfoTitle: 'Contact Info & Social Links',
  contactInfoSubtitle: 'Manage direct inquiry channels displayed in the footer and contact page',
  contactInfoDirectSection: 'Direct Contact Details',
  contactInfoSocialSection: 'Social Media Links',
  contactInfoEmailLabel: 'Email Address',
  contactInfoPhoneLabel: 'Phone Number',
  contactInfoHoursArLabel: 'Working Hours (Arabic)',
  contactInfoHoursEnLabel: 'Working Hours (English)',
  contactInfoWhatsappLabel: 'WhatsApp URL',
  contactInfoFacebookLabel: 'Facebook URL',
  contactInfoInstagramLabel: 'Instagram URL',
  contactInfoOptionalHint: 'Leave empty to hide this icon from the public site.',
  contactInfoLastUpdated: 'Last updated:',
  contactInfoSaveBtn: 'Save Contact Settings',
  contactInfoSavedSuccess: 'Contact settings saved and updated on the public site.',
  contactInfoLoadError: 'Could not load contact settings.',
  contactInfoSaveError: 'Failed to save contact settings. Please check your inputs.',
  contactInfoUrlInvalid: 'Enter a valid http:// or https:// URL.',
  contactInfoRequiredError: 'This field is required.',
  contactInfoEmailError: 'Enter a valid email address.',

  heroSettingsTitle: 'Hero Section Manager',
  heroSettingsSubtitle: 'Customize the home page hero background image, overlay darkness, and bilingual text',
  heroSettingsPreviewTitle: 'Live Preview',
  heroSettingsPreviewDesc: 'Preview how the hero section appears on the home page before saving',
  heroSettingsBgSection: 'Background Media & Readability Overlay',
  heroSettingsBgUrlLabel: 'Background Image Path or URL (Fallback / Poster)',
  heroSettingsUploadBg: 'Upload Background Image',
  heroSettingsResetBg: 'Reset Default Image',
  heroSettingsBgHint: 'Supports JPG, PNG, or WEBP up to 8 MB. Used as poster/fallback when a video is active.',
  heroSettingsVideoUrlLabel: 'Background Video Path or URL (Optional)',
  heroSettingsUploadVideo: 'Upload Video',
  heroSettingsClearVideo: 'Remove Video',
  heroSettingsVideoHint: 'Supports MP4 or WEBM up to 35 MB. Plays muted & looped behind the overlay (falls back to image on reduced motion).',
  heroSettingsVideoFileError: 'Invalid video file. Please upload an MP4 or WEBM file up to 35 MB.',
  heroSettingsOverlayLabel: 'Dark Overlay Opacity',
  heroSettingsOverlayHint: 'Adjust overlay darkness so white text stays crisp over any background image.',
  heroSettingsArSection: 'Arabic Content (RTL)',
  heroSettingsEnSection: 'English Content (LTR)',
  heroSettingsEyebrowLabel: 'Top Badge Text',
  heroSettingsMainTitleLabel: 'Main Animated Headline',
  heroSettingsSubtitleLabel: 'Supporting Paragraph',
  heroSettingsPrimaryCtaLabel: 'Primary Button',
  heroSettingsSecondaryCtaLabel: 'Secondary Button',
  heroSettingsHighlightsLabel: 'Bottom 4 Highlights',
  heroSettingsSaveBtn: 'Save Hero Section',
  heroSettingsResetTexts: 'Reset Default Texts',
  heroSettingsSavedSuccess: 'Homepage section settings saved and updated on the public home page.',
  heroSettingsLoadError: 'Could not load hero section settings.',
  heroSettingsSaveError: 'Failed to save hero settings. Please fill in all required fields.',
  heroSettingsFileError: 'Only JPG, PNG, or WEBP images up to 8 MB are allowed.',

  foundersTitle: 'Founders Directory',
  foundersSubtitle: 'Manage founder photos, education, personal portfolios, and direct contact details',
  foundersAddBtn: 'Add Founder',
  foundersEmpty: 'No founders added yet.',
  foundersEditTitle: 'Edit Founder',
  foundersCreateTitle: 'Add Founder Profile',
  foundersUploadPhoto: 'Upload Photo',
  foundersPhotoUrlPlaceholder: 'Or paste photo URL...',
  foundersPhotoError: 'Only JPG, PNG, or WEBP images up to 5 MB are allowed.',
  foundersNameAr: 'Full Name (Arabic)',
  foundersNameEn: 'Full Name (English)',
  foundersRoleAr: 'Role / Title (Arabic)',
  foundersRoleEn: 'Role / Title (English)',
  foundersEducationLabel: 'Education',
  foundersEducationAr: 'Education (Arabic)',
  foundersEducationEn: 'Education (English)',
  foundersBioAr: 'Bio / Portfolio Summary (Arabic)',
  foundersBioEn: 'Bio / Portfolio Summary (English)',
  foundersPortfolioUrl: 'Personal Portfolio URL',
  foundersDeleteTitle: 'Delete Founder Profile',
  foundersDeleteText: 'Are you sure you want to delete this founder profile:',
  foundersValidationError: 'Please fill in the required Arabic & English name and role fields.',
  foundersSaveError: 'Failed to save founder profile. Please check URLs and email format.',

  notificationsTitle: 'Notifications Center',
  notificationsSubtitle: 'Real-time alerts for new project requests and inquiries',
  markAllRead: 'Mark All as Read',
  tabAll: 'All Notifications',
  tabUnreadOnly: 'Unread Only',
  emptyNotifications: 'No notifications yet.',
  emptyUnreadNotifications: 'You are all caught up! No unread notifications.',
  markAsRead: 'Mark Read',
  markAsUnread: 'Mark Unread',
  viewRecord: 'Open Item',
  typeProjectRequest: 'Project Request',
  typeContactMessage: 'Contact Inquiry',
  typeSystem: 'System',
  readLabel: 'Read',
  unreadLabel: 'Unread',
  pushTitle: 'Browser Push Notifications',
  pushSubtitle: 'Receive instant desktop/mobile alerts even when the dashboard tab is closed',
  pushEnabled: 'Active on this device',
  pushDisabled: 'Not enabled on this device',
  pushBlocked: 'Blocked in browser settings — please allow notifications for this site',
  pushUnsupported: 'This browser does not support Web Push notifications',
  pushNotConfigured: 'Web Push keys are not configured on the server yet',
  pushEnableBtn: 'Enable Notifications',
  pushDisableBtn: 'Disable Notifications',
  pushTestBtn: 'Send Test',
  pushTestSent: 'Test notification sent.',
  pushTestFailed: 'Could not send test notification.',
  pushEnabledSuccess: 'Browser notifications enabled on this device.',
  pushDisabledSuccess: 'Browser notifications disabled on this device.',
  pushErrorGeneric: 'Unable to update push notification settings. Please try again.',

  requestsTitle: 'Project Requests',
  requestsSubtitle: 'Review and manage submitted project specifications',
  requestsSearchPlaceholder: 'Search by reference, name, email, or company...',
  requestsEmpty: 'No project requests match your filter.',
  requestsDetails: 'Request Details',
  requestsClientProfile: 'Client Profile',
  requestsReturningBadge: 'Returning Client',
  requestsOpenDetail: 'Full View',
  requestsUpdateStatus: 'Update Status',
  requestsInternalNotes: 'Internal Notes',
  requestsScopeFeatures: 'Selected Features',
  requestsDescription: 'Project Description',
  requestsBack: 'Back to Requests',
  requestsComplexity: 'Complexity',
  requestsReference: 'Reference',

  messagesTitle: 'Contact Messages',
  messagesSubtitle: 'Manage inquiries submitted through the website contact form',
  messagesSearchPlaceholder: 'Search by name, email, phone, subject, or message...',
  messagesEmpty: 'No contact messages match your filter.',
  messagesReplyEmail: 'Reply by Email',
  messagesMessageBody: 'Message Content',
  messagesSenderInfo: 'Sender Details',
  messagesMarkReplied: 'Mark Replied',
  messagesMarkRead: 'Mark Read',
  messagesArchive: 'Archive',

  clientsTitle: 'Clients Directory',
  clientsSubtitle: 'Track client accounts, project histories, portal messages, and internal notes',
  clientsSearchPlaceholder: 'Search by name, email, phone, or company...',
  clientsEmpty: 'No clients match your filter.',
  clientsNewClient: 'New Client',
  clientsReturningClient: 'Returning',
  clientsTotalRequests: 'Requests',
  clientsUnreadMsgs: 'Unread',
  clientsLastActivity: 'Last Request',
  clientsDuplicateBadge: 'Duplicate Phone',
  clientsEditProfile: 'Edit Client',
  clientsDeleteProfile: 'Delete Client',
  clientsMergeBtn: 'Merge Into This',
  clientsMergeConfirmTitle: 'Confirm Client Merge',
  clientsMergeConfirmText: 'All requests, portal messages, and internal notes from the duplicate profile will be moved into this client, and the duplicate profile will be removed. Continue?',
  clientsDeleteConfirmTitle: 'Delete Client Profile',
  clientsDeleteConfirmText: 'Are you sure you want to delete this client profile? Associated project requests will be preserved without a linked client.',
  clientsTabRequests: 'Project Requests',
  clientsTabMessages: 'Portal Messages',
  clientsTabNotes: 'Internal Notes',
  clientsAddNotePlaceholder: 'Write an internal note visible only to admins...',
  clientsSaveNote: 'Add Note',
  clientsReplyPlaceholder: 'Write your reply to the client portal inbox...',
  clientsReplySubjectPlaceholder: 'Subject (optional)',
  clientsSendReply: 'Send Reply',
  clientsBack: 'Back to Clients',
  clientsFullName: 'Full Name',

  portfolioTitle: 'Portfolio Projects',
  portfolioSubtitle: 'Create, edit, publish, and organize public case studies',
  portfolioAddBtn: 'Add Project',
  portfolioSearchPlaceholder: 'Search by title, slug, or description...',
  portfolioEmpty: 'No portfolio projects yet.',
  portfolioEditTitle: 'Edit Project',
  portfolioCreateTitle: 'New Portfolio Project',
  portfolioFieldTitle: 'Project Title',
  portfolioFieldSlug: 'URL Slug',
  portfolioFieldCategory: 'Category',
  portfolioFieldOrder: 'Display Order',
  portfolioFieldShortDesc: 'Short Summary',
  portfolioFieldDesc: 'Full Case Study Description',
  portfolioFieldTech: 'Technologies (comma-separated)',
  portfolioFieldThumbnail: 'Thumbnail Image',
  portfolioFieldLiveUrl: 'Live Project URL (optional)',
  portfolioFieldFeatured: 'Featured on Home Page',
  portfolioFieldPublished: 'Published (Public)',
  portfolioUploadImage: 'Upload Image',
  portfolioUploading: 'Uploading...',
  portfolioDeleteTitle: 'Delete Portfolio Project',
  portfolioDeleteText: 'This will permanently delete the project and its local thumbnail. Continue?',

  showcaseTitle: 'Our Clients (Showcase)',
  showcaseSubtitle: 'Manage partner and client logos shown on the public website',
  showcaseAddBtn: 'Add Client Logo',
  showcaseEmpty: 'No showcase clients added yet.',
  showcaseEditTitle: 'Edit Showcase Client',
  showcaseCreateTitle: 'Add Showcase Client',
  showcaseFieldName: 'Client / Brand Name',
  showcaseFieldDesc: 'Short Description (optional)',
  showcaseFieldLogo: 'Logo Image',
  showcaseFieldWebsite: 'Website URL (optional)',
  showcaseFieldOrder: 'Display Order',
  showcaseFieldPublished: 'Published (Visible)',
  showcaseUploadLogo: 'Upload Logo',
  showcaseDeleteTitle: 'Delete Showcase Client',
  showcaseDeleteText: 'Are you sure you want to remove this client logo from the public site?',
  showcaseFileError: 'Only JPG, PNG, WEBP, or SVG files up to 5 MB are allowed.',

  partnersTitle: 'Our Partners',
  partnersSubtitle: 'Manage strategic & technology partners showcased in the 3D home section',
  partnersAddBtn: 'Add Partner',
  partnersEmpty: 'No partners added yet.',
  partnersEditTitle: 'Edit Partner',
  partnersCreateTitle: 'Add New Partner',
  partnersFieldName: 'Partner Name',
  partnersFieldTagAr: 'Partnership Label (Arabic)',
  partnersFieldTagEn: 'Partnership Label (English)',
  partnersFieldDesc: 'Short Description (optional)',
  partnersFieldLogo: 'Partner Logo',
  partnersFieldOrder: 'Display Order',
  partnersFieldPublished: 'Published (Visible)',
  partnersUploadLogo: 'Upload Logo',
  partnersDeleteTitle: 'Delete Partner',
  partnersDeleteText: 'Are you sure you want to remove this partner from the public 3D showcase?',

  settingsTitle: 'Account Settings',
  settingsSubtitle: 'Manage your founder profile, login email, and password',
  settingsProfileTitle: 'Founder Profile',
  settingsFullName: 'Full Name',
  settingsSaveName: 'Save Name',
  settingsEmailTitle: 'Change Login Email',
  settingsNewEmail: 'New Email Address',
  settingsCurrentPassword: 'Current Password',
  settingsUpdateEmail: 'Update Email',
  settingsPasswordTitle: 'Change Password',
  settingsNewPassword: 'New Password',
  settingsConfirmPassword: 'Confirm New Password',
  settingsUpdatePassword: 'Update Password',
  settingsRequired: 'This field is required.',
  settingsMinPassword: 'Password must be at least 6 characters.',
  settingsPasswordMismatch: 'Passwords do not match.',

  loginTitle: 'Founder Admin Sign In',
  loginSubtitle: 'Sign in with your administrator credentials to manage INVOX',
  loginEmailLabel: 'Email Address',
  loginPasswordLabel: 'Password',
  loginSubmit: 'Sign In',
  loginSubmitting: 'Signing in...',
  loginBackHome: 'Back to Public Website',
  loginInvalidEmail: 'Please enter a valid email address.',
  loginPasswordRequired: 'Password is required.',
  loginPasswordMin: 'Password must be at least 6 characters.'
};

const AR_STRINGS: AdminStrings = {
  brandTag: 'لوحة تحكم المؤسسين',
  navSection: 'الإدارة',
  navOverview: 'نظرة عامة',
  navProjectRequests: 'طلبات المشاريع',
  navClients: 'العملاء',
  navContactMessages: 'رسائل التواصل',
  navPortfolio: 'معرض الأعمال',
  navShowcaseClients: 'شعارات العملاء',
  navPartners: 'شركائنا',
  navFounders: 'المؤسسون',
  navHeroSettings: 'أقسام الصفحة الرئيسية',
  navContactInfo: 'بيانات التواصل والروابط',
  navNotifications: 'الإشعارات',
  navSettings: 'الإعدادات',
  topbarTitle: 'مركز التحكم التنفيذي',
  founderRole: 'مؤسس / مدير النظام',
  signOut: 'تسجيل الخروج',
  publicWebsite: 'الموقع العام',
  statusConnected: 'الاتصال المباشر فعّال',
  statusConnecting: 'جاري الاتصال...',
  statusReconnecting: 'إعادة الاتصال...',
  statusOffline: 'غير متصل',
  toggleSidebar: 'طي / فتح القائمة الجانبية',
  openMenu: 'فتح القائمة',
  closeMenu: 'إغلاق القائمة',
  switchToLight: 'التبديل للوضع الفاتح',
  switchToDark: 'التبديل للوضع الداكن',
  switchLangLabel: 'EN',
  logoutTitle: 'تأكيد تسجيل الخروج',
  logoutText: 'هل أنت متأكد من إنهاء جلسة الإدارة والعودة للصفحة الرئيسية؟',
  cancel: 'إلغاء',
  dismiss: 'إغلاق',

  refresh: 'تحديث',
  tryAgain: 'إعادة المحاولة',
  save: 'حفظ التغييرات',
  saving: 'جاري الحفظ...',
  delete: 'حذف',
  deleting: 'جاري الحذف...',
  edit: 'تعديل',
  create: 'إنشاء',
  close: 'إغلاق',
  view: 'عرض',
  previous: 'السابق',
  next: 'التالي',
  pageOf: 'صفحة',
  all: 'الكل',
  loading: 'جاري التحميل...',
  errorUnauthorized: 'انتهت الجلسة، يرجى تسجيل الدخول مجدداً.',
  errorGeneric: 'تعذر تحميل البيانات من السيرفر. حاول مرة أخرى.',
  actions: 'إجراءات',
  status: 'الحالة',
  date: 'التاريخ',
  email: 'البريد الإلكتروني',
  phone: 'رقم الهاتف',
  company: 'الشركة',
  search: 'بحث',
  published: 'منشور',
  draft: 'مسودة',
  featured: 'مميز',
  publish: 'نشر',
  unpublish: 'إخفاء',
  reloadSaved: 'إعادة تحميل المحفوظ',

  overviewTitle: 'نظرة عامة على العمليات',
  overviewSubtitle: 'إحصائيات مباشرة للطلبات وأحدث تفاعلات العملاء',
  kpiTotalRequests: 'طلبات المشاريع',
  kpiPendingReview: 'بانتظار المراجعة',
  kpiTotalInquiries: 'إجمالي الرسائل',
  kpiUnreadMessages: 'رسائل غير مقروءة',
  kpiLiveCaseStudies: 'مشاريع منشورة',
  kpiUnreadAlerts: 'تنبيهات غير مقروءة',
  metaNew: 'جديد',
  metaAwaitingReview: 'بانتظار المراجعة',
  metaInReview: 'قيد المراجعة',
  metaUnread: 'غير مقروء',
  linkViewMessages: 'عرض الرسائل',
  linkManagePortfolio: 'إدارة الأعمال',
  linkNotificationsCenter: 'مركز الإشعارات',
  recentRequestsTitle: 'أحدث طلبات المشاريع',
  recentRequestsSub: 'آخر المواصفات والطلبات الواردة من العملاء',
  viewAllRequests: 'عرض كل الطلبات',
  emptyRequests: 'لا توجد طلبات مشاريع حتى الآن.',
  recentMessagesTitle: 'أحدث رسائل التواصل',
  recentMessagesSub: 'آخر الرسائل الواردة من نموذج تواصل معنا',
  viewAllMessages: 'عرض كل الرسائل',
  emptyMessages: 'لا توجد رسائل تواصل حتى الآن.',
  colClient: 'العميل',
  colTypeScope: 'النوع والنطاق',
  colSender: 'المرسل',
  colSubject: 'الموضوع',

  contactInfoTitle: 'بيانات التواصل وروابط السوشيال',
  contactInfoSubtitle: 'تحكم في البريد والهاتف ومواعيد العمل والروابط الظاهرة في الفوتر وصفحة التواصل',
  contactInfoDirectSection: 'بيانات التواصل المباشر',
  contactInfoSocialSection: 'روابط منصات التواصل',
  contactInfoEmailLabel: 'البريد الإلكتروني',
  contactInfoPhoneLabel: 'رقم الهاتف',
  contactInfoHoursArLabel: 'مواعيد العمل (بالعربي)',
  contactInfoHoursEnLabel: 'مواعيد العمل (بالإنجليزي)',
  contactInfoWhatsappLabel: 'رابط واتساب',
  contactInfoFacebookLabel: 'رابط فيسبوك',
  contactInfoInstagramLabel: 'رابط إنستغرام',
  contactInfoOptionalHint: 'اترك الحقل فارغاً لإخفاء الأيقونة من الموقع العام.',
  contactInfoLastUpdated: 'آخر تحديث:',
  contactInfoSaveBtn: 'حفظ بيانات التواصل',
  contactInfoSavedSuccess: 'تم حفظ بيانات التواصل وتحديثها في الموقع العام بنجاح.',
  contactInfoLoadError: 'تعذر تحميل بيانات التواصل.',
  contactInfoSaveError: 'فشل حفظ البيانات. يرجى مراجعة الحقول.',
  contactInfoUrlInvalid: 'أدخل رابطاً صالحاً يبدأ بـ http:// أو https://',
  contactInfoRequiredError: 'هذا الحقل مطلوب.',
  contactInfoEmailError: 'يرجى إدخال بريد إلكتروني صالح.',

  heroSettingsTitle: 'إدارة القسم الرئيسي (الهيرو)',
  heroSettingsSubtitle: 'تحكم في صورة الخلفية، درجة التعتيم، وكل النصوص العربية والإنجليزية في واجهة الصفحة الرئيسية',
  heroSettingsPreviewTitle: 'معاينة مباشرة',
  heroSettingsPreviewDesc: 'شاهد شكل الهيرو قبل الحفظ والنشر على الصفحة الرئيسية',
  heroSettingsBgSection: 'خلفية القسم الرئيسي ودرجة التعتيم',
  heroSettingsBgUrlLabel: 'رابط أو مسار صورة الخلفية (صورة بديلة / غلاف للفيديو)',
  heroSettingsUploadBg: 'رفع صورة خلفية جديدة',
  heroSettingsResetBg: 'استعادة الصورة الافتراضية',
  heroSettingsBgHint: 'الصيغ المسموحة: JPG أو PNG أو WEBP بحد أقصى 8 ميجا. تُستخدم كغلاف وبديل تلقائي عند تفعيل فيديو.',
  heroSettingsVideoUrlLabel: 'رابط أو مسار فيديو الخلفية (اختياري)',
  heroSettingsUploadVideo: 'رفع فيديو',
  heroSettingsClearVideo: 'إزالة الفيديو',
  heroSettingsVideoHint: 'الصيغ المسموحة: MP4 أو WEBM بحد أقصى 35 ميجا. يعمل صامتاً وبشكل متكرر خلف طبقة التعتيم.',
  heroSettingsVideoFileError: 'ملف الفيديو غير صالح. يُرجى رفع ملف MP4 أو WEBM بحد أقصى 35 ميجا.',
  heroSettingsOverlayLabel: 'درجة التعتيم فوق الخلفية',
  heroSettingsOverlayHint: 'اضبط درجة التعتيم ليبقى النص الأبيض واضحاً مع أي صورة خلفية.',
  heroSettingsArSection: 'المحتوى العربي',
  heroSettingsEnSection: 'المحتوى الإنجليزي',
  heroSettingsEyebrowLabel: 'الشارة العلوية',
  heroSettingsMainTitleLabel: 'العنوان الرئيسي المتحرك',
  heroSettingsSubtitleLabel: 'النص التعريفي أسفل العنوان',
  heroSettingsPrimaryCtaLabel: 'الزر الأساسي',
  heroSettingsSecondaryCtaLabel: 'الزر الثانوي',
  heroSettingsHighlightsLabel: 'المزايا الأربع أسفل الهيرو',
  heroSettingsSaveBtn: 'حفظ إعدادات الهيرو',
  heroSettingsResetTexts: 'استعادة النصوص الافتراضية',
  heroSettingsSavedSuccess: 'تم حفظ إعدادات القسم وتحديث الصفحة الرئيسية بنجاح.',
  heroSettingsLoadError: 'تعذر تحميل إعدادات الهيرو.',
  heroSettingsSaveError: 'فشل حفظ الإعدادات. يرجى التأكد من ملء جميع الحقول المطلوبة.',
  heroSettingsFileError: 'يُسمح فقط بصور JPG أو PNG أو WEBP بحد أقصى 8 ميجابايت.',

  foundersTitle: 'إدارة المؤسسين',
  foundersSubtitle: 'تحكم في صور المؤسسين، التعليم، روابط البورتفوليو، وأرقام ووسائل التواصل الظاهرة في صفحة المؤسسين',
  foundersAddBtn: 'إضافة مؤسس',
  foundersEmpty: 'لم تتم إضافة بيانات المؤسسين بعد.',
  foundersEditTitle: 'تعديل بيانات المؤسس',
  foundersCreateTitle: 'إضافة مؤسس جديد',
  foundersUploadPhoto: 'رفع صورة شخصية',
  foundersPhotoUrlPlaceholder: 'أو الصق رابط الصورة مباشرة...',
  foundersPhotoError: 'يُسمح فقط بصور JPG أو PNG أو WEBP بحد أقصى 5 ميجابايت.',
  foundersNameAr: 'الاسم الكامل (عربي)',
  foundersNameEn: 'الاسم الكامل (إنجليزي)',
  foundersRoleAr: 'المسمى الوظيفي (عربي)',
  foundersRoleEn: 'المسمى الوظيفي (إنجليزي)',
  foundersEducationLabel: 'التعليم',
  foundersEducationAr: 'التعليم والمؤهل (عربي)',
  foundersEducationEn: 'التعليم والمؤهل (إنجليزي)',
  foundersBioAr: 'نبذة / خبرات وبورتفوليو (عربي)',
  foundersBioEn: 'نبذة / خبرات وبورتفوليو (إنجليزي)',
  foundersPortfolioUrl: 'رابط البورتفوليو الشخصي',
  foundersDeleteTitle: 'حذف ملف المؤسس',
  foundersDeleteText: 'هل أنت متأكد من حذف بيانات المؤسس:',
  foundersValidationError: 'يرجى إدخال الاسم والمسمى الوظيفي بالعربي والإنجليزي بشكل صحيح.',
  foundersSaveError: 'تعذر حفظ البيانات. تأكد من صحة الروابط والبريد الإلكتروني.',

  notificationsTitle: 'مركز الإشعارات',
  notificationsSubtitle: 'تنبيهات لحظية لطلبات المشاريع ورسائل العملاء الجديدة',
  markAllRead: 'تحديد الكل كمقروء',
  tabAll: 'كل الإشعارات',
  tabUnreadOnly: 'غير المقروءة فقط',
  emptyNotifications: 'لا توجد إشعارات حتى الآن.',
  emptyUnreadNotifications: 'كل الإشعارات مقروءة، لا توجد تنبيهات جديدة.',
  markAsRead: 'تحديد كمقروء',
  markAsUnread: 'تحديد كغير مقروء',
  viewRecord: 'فتح السجل',
  typeProjectRequest: 'طلب مشروع',
  typeContactMessage: 'رسالة تواصل',
  typeSystem: 'نظام',
  readLabel: 'مقروء',
  unreadLabel: 'غير مقروء',
  pushTitle: 'إشعارات المتصفح الفورية (Web Push)',
  pushSubtitle: 'استقبل تنبيهات فورية على الكمبيوتر أو الموبايل حتى لو كانت الصفحة مغلقة',
  pushEnabled: 'مفعّلة على هذا الجهاز',
  pushDisabled: 'غير مفعّلة على هذا الجهاز',
  pushBlocked: 'الإشعارات محظورة من إعدادات المتصفح — يرجى السماح بها لهذا الموقع',
  pushUnsupported: 'هذا المتصفح لا يدعم إشعارات الويب (Web Push)',
  pushNotConfigured: 'مفاتيح الإشعارات (VAPID) غير مُعدّة على السيرفر بعد',
  pushEnableBtn: 'تفعيل الإشعارات',
  pushDisableBtn: 'إيقاف الإشعارات',
  pushTestBtn: 'إرسال إشعار تجريبي',
  pushTestSent: 'تم إرسال الإشعار التجريبي.',
  pushTestFailed: 'تعذر إرسال الإشعار التجريبي.',
  pushEnabledSuccess: 'تم تفعيل إشعارات المتصفح على هذا الجهاز.',
  pushDisabledSuccess: 'تم إيقاف إشعارات المتصفح على هذا الجهاز.',
  pushErrorGeneric: 'تعذر تحديث إعدادات الإشعارات. يرجى المحاولة مرة أخرى.',

  requestsTitle: 'طلبات المشاريع',
  requestsSubtitle: 'مراجعة وإدارة جميع طلبات المشاريع الواردة',
  requestsSearchPlaceholder: 'ابحث برقم المرجع أو الاسم أو البريد أو الشركة...',
  requestsEmpty: 'لا توجد طلبات تطابق البحث.',
  requestsDetails: 'تفاصيل الطلب',
  requestsClientProfile: 'بيانات العميل',
  requestsReturningBadge: 'عميل متكرر',
  requestsOpenDetail: 'عرض كامل',
  requestsUpdateStatus: 'تحديث الحالة',
  requestsInternalNotes: 'ملاحظات داخلية',
  requestsScopeFeatures: 'المميزات المطلوبة',
  requestsDescription: 'وصف المشروع',
  requestsBack: 'العودة للطلبات',
  requestsComplexity: 'درجة التعقيد',
  requestsReference: 'المرجع',

  messagesTitle: 'رسائل التواصل',
  messagesSubtitle: 'إدارة الرسائل الواردة من نموذج تواصل معنا',
  messagesSearchPlaceholder: 'ابحث بالاسم أو البريد أو الهاتف أو الموضوع أو النص...',
  messagesEmpty: 'لا توجد رسائل تطابق البحث.',
  messagesReplyEmail: 'رد عبر البريد',
  messagesMessageBody: 'نص الرسالة',
  messagesSenderInfo: 'بيانات المرسل',
  messagesMarkReplied: 'تم الرد',
  messagesMarkRead: 'تحديد كمقروء',
  messagesArchive: 'أرشفة',

  clientsTitle: 'دليل العملاء',
  clientsSubtitle: 'متابعة حسابات العملاء وسجل الطلبات ورسائل البوابة والملاحظات الداخلية',
  clientsSearchPlaceholder: 'ابحث بالاسم أو البريد أو الهاتف أو الشركة...',
  clientsEmpty: 'لا يوجد عملاء يطابقون البحث.',
  clientsNewClient: 'عميل جديد',
  clientsReturningClient: 'عميل متكرر',
  clientsTotalRequests: 'الطلبات',
  clientsUnreadMsgs: 'غير مقروء',
  clientsLastActivity: 'آخر طلب',
  clientsDuplicateBadge: 'هاتف مكرر',
  clientsEditProfile: 'تعديل العميل',
  clientsDeleteProfile: 'حذف العميل',
  clientsMergeBtn: 'دمج في هذا الحساب',
  clientsMergeConfirmTitle: 'تأكيد دمج الحسابين',
  clientsMergeConfirmText: 'سيتم نقل كل الطلبات والرسائل والملاحظات الداخلية من الحساب المكرر إلى هذا العميل وحذف الحساب المكرر نهائياً. هل تريد المتابعة؟',
  clientsDeleteConfirmTitle: 'حذف ملف العميل',
  clientsDeleteConfirmText: 'هل أنت متأكد من حذف ملف هذا العميل؟ ستظل طلبات المشاريع محفوظة بدون ربط بالعميل.',
  clientsTabRequests: 'طلبات المشاريع',
  clientsTabMessages: 'رسائل البوابة',
  clientsTabNotes: 'ملاحظات داخلية',
  clientsAddNotePlaceholder: 'اكتب ملاحظة داخلية تظهر للإدارة فقط...',
  clientsSaveNote: 'إضافة ملاحظة',
  clientsReplyPlaceholder: 'اكتب ردك لإرساله إلى صندوق العميل...',
  clientsReplySubjectPlaceholder: 'الموضوع (اختياري)',
  clientsSendReply: 'إرسال الرد',
  clientsBack: 'العودة للعملاء',
  clientsFullName: 'الاسم الكامل',

  portfolioTitle: 'معرض الأعمال',
  portfolioSubtitle: 'إضافة وتعديل ونشر دراسات الحالة والمشاريع في الموقع العام',
  portfolioAddBtn: 'إضافة مشروع',
  portfolioSearchPlaceholder: 'ابحث بالعنوان أو الرابط أو الوصف...',
  portfolioEmpty: 'لا توجد مشاريع مضافة حتى الآن.',
  portfolioEditTitle: 'تعديل المشروع',
  portfolioCreateTitle: 'إضافة مشروع جديد',
  portfolioFieldTitle: 'عنوان المشروع',
  portfolioFieldSlug: 'الرابط المختصر (Slug)',
  portfolioFieldCategory: 'التصنيف',
  portfolioFieldOrder: 'ترتيب العرض',
  portfolioFieldShortDesc: 'وصف مختصر',
  portfolioFieldDesc: 'وصف كامل للمشروع',
  portfolioFieldTech: 'التقنيات (مفصولة بفاصلة)',
  portfolioFieldThumbnail: 'صورة الغلاف',
  portfolioFieldLiveUrl: 'رابط المشروع المباشر (اختياري)',
  portfolioFieldFeatured: 'مميز في الصفحة الرئيسية',
  portfolioFieldPublished: 'منشور للعامة',
  portfolioUploadImage: 'رفع صورة',
  portfolioUploading: 'جاري الرفع...',
  portfolioDeleteTitle: 'حذف المشروع',
  portfolioDeleteText: 'سيتم حذف المشروع وصورته المحلية نهائياً. هل تريد المتابعة؟',

  showcaseTitle: 'شعارات العملاء',
  showcaseSubtitle: 'إدارة شعارات الشركات والعملاء الظاهرة في صفحة عملاؤنا بالموقع العام',
  showcaseAddBtn: 'إضافة شعار عميل',
  showcaseEmpty: 'لا يوجد عملاء مضافون للعرض حتى الآن.',
  showcaseEditTitle: 'تعديل بيانات العميل',
  showcaseCreateTitle: 'إضافة شعار عميل جديد',
  showcaseFieldName: 'اسم الشركة / العميل',
  showcaseFieldDesc: 'وصف مختصر (اختياري)',
  showcaseFieldLogo: 'شعار العميل',
  showcaseFieldWebsite: 'رابط الموقع (اختياري)',
  showcaseFieldOrder: 'ترتيب العرض',
  showcaseFieldPublished: 'منشور (ظاهر للعامة)',
  showcaseUploadLogo: 'رفع شعار',
  showcaseDeleteTitle: 'حذف شعار العميل',
  showcaseDeleteText: 'هل أنت متأكد من إزالة شعار هذا العميل من الموقع العام؟',
  showcaseFileError: 'يُسمح فقط بملفات JPG أو PNG أو WEBP أو SVG بحجم أقصى 5 ميجابايت.',

  partnersTitle: 'شركائنا',
  partnersSubtitle: 'إدارة الشركاء الاستراتيجيين والتقنيين الظاهرين في عرض الـ 3D بالصفحة الرئيسية',
  partnersAddBtn: 'إضافة شريك',
  partnersEmpty: 'لا يوجد شركاء مضافون حتى الآن.',
  partnersEditTitle: 'تعديل بيانات الشريك',
  partnersCreateTitle: 'إضافة شريك جديد',
  partnersFieldName: 'اسم الشريك',
  partnersFieldTagAr: 'نوع الشراكة (عربي)',
  partnersFieldTagEn: 'نوع الشراكة (إنجليزي)',
  partnersFieldDesc: 'نبذة مختصرة عن الشراكة (اختياري)',
  partnersFieldLogo: 'لوجو الشريك',
  partnersFieldOrder: 'ترتيب العرض',
  partnersFieldPublished: 'منشور (ظاهر في الرئيسية)',
  partnersUploadLogo: 'رفع لوجو',
  partnersDeleteTitle: 'حذف الشريك',
  partnersDeleteText: 'هل أنت متأكد من إزالة هذا الشريك من العرض ثلاثي الأبعاد في الموقع؟',

  settingsTitle: 'إعدادات الحساب',
  settingsSubtitle: 'إدارة اسم الحساب والبريد الإلكتروني وكلمة المرور',
  settingsProfileTitle: 'الملف الشخصي',
  settingsFullName: 'الاسم الكامل',
  settingsSaveName: 'حفظ الاسم',
  settingsEmailTitle: 'تغيير البريد الإلكتروني',
  settingsNewEmail: 'البريد الإلكتروني الجديد',
  settingsCurrentPassword: 'كلمة المرور الحالية',
  settingsUpdateEmail: 'تحديث البريد',
  settingsPasswordTitle: 'تغيير كلمة المرور',
  settingsNewPassword: 'كلمة المرور الجديدة',
  settingsConfirmPassword: 'تأكيد كلمة المرور الجديدة',
  settingsUpdatePassword: 'تحديث كلمة المرور',
  settingsRequired: 'هذا الحقل مطلوب.',
  settingsMinPassword: 'كلمة المرور يجب أن تكون 6 أحرف على الأقل.',
  settingsPasswordMismatch: 'كلمتا المرور غير متطابقتين.',

  loginTitle: 'تسجيل دخول الإدارة',
  loginSubtitle: 'أدخل بيانات حساب المؤسس للوصول إلى لوحة تحكم إنفوكس',
  loginEmailLabel: 'البريد الإلكتروني',
  loginPasswordLabel: 'كلمة المرور',
  loginSubmit: 'تسجيل الدخول',
  loginSubmitting: 'جاري الدخول...',
  loginBackHome: 'العودة للموقع العام',
  loginInvalidEmail: 'يرجى إدخال بريد إلكتروني صالح.',
  loginPasswordRequired: 'كلمة المرور مطلوبة.',
  loginPasswordMin: 'كلمة المرور يجب أن تكون 6 أحرف على الأقل.'
};

@Injectable({
  providedIn: 'root'
})
export class AdminI18nService {
  private readonly loc = inject(LocalizationService);

  readonly lang = computed(() => this.loc.currentLang());
  readonly isRtl = computed(() => this.loc.isRtl());

  t<K extends keyof AdminStrings>(key: K): string {
    return (this.loc.isRtl() ? AR_STRINGS : EN_STRINGS)[key];
  }

  toggleLanguage(): void {
    this.loc.toggleLanguage();
  }

  statusLabel(status: string | null | undefined): string {
    if (!status) return '';
    const mapAr: Record<string, string> = {
      New: 'جديد',
      InReview: 'قيد المراجعة',
      Contacted: 'تم التواصل',
      InProgress: 'قيد التنفيذ',
      Completed: 'مكتمل',
      Archived: 'مؤرشف',
      Unread: 'غير مقروء',
      Read: 'مقروء',
      Replied: 'تم الرد'
    };
    const mapEn: Record<string, string> = {
      New: 'New',
      InReview: 'In Review',
      Contacted: 'Contacted',
      InProgress: 'In Progress',
      Completed: 'Completed',
      Archived: 'Archived',
      Unread: 'Unread',
      Read: 'Read',
      Replied: 'Replied'
    };
    return (this.loc.isRtl() ? mapAr : mapEn)[status] ?? status;
  }

  projectTypeLabel(type: string | null | undefined): string {
    if (!type) return '';
    const key = type.toLowerCase();
    const mapAr: Record<string, string> = {
      'corporate-website': 'موقع شركة',
      'web application': 'تطبيق ويب',
      'web-app': 'تطبيق ويب',
      'web': 'تطبيق ويب',
      'landing-page': 'صفحة هبوط',
      'ecommerce-store': 'متجر إلكتروني',
      'mobile-app': 'تطبيق موبايل',
      'mobile application': 'تطبيق موبايل',
      'mobile': 'تطبيق موبايل',
      'saas-platform': 'منصة SaaS',
      'saas platform': 'منصة SaaS',
      'saas': 'منصة SaaS',
      'erp-system': 'نظام ERP وإدارة أعمال',
      'erp system': 'نظام ERP وإدارة أعمال',
      'erp': 'نظام ERP',
      'custom-software': 'ذكاء اصطناعي وبرمجيات خاصة',
      'ai solution': 'حلول ذكاء اصطناعي',
      'ai': 'ذكاء اصطناعي',
      'other': 'حل مخصص آخر'
    };
    const mapEn: Record<string, string> = {
      'corporate-website': 'Corporate Website',
      'web application': 'Web Application',
      'web-app': 'Web Application',
      'web': 'Web Application',
      'landing-page': 'Landing Page',
      'ecommerce-store': 'E-commerce Platform',
      'mobile-app': 'Mobile Application',
      'mobile application': 'Mobile Application',
      'mobile': 'Mobile Application',
      'saas-platform': 'SaaS Platform',
      'saas platform': 'SaaS Platform',
      'saas': 'SaaS Platform',
      'erp-system': 'ERP / Business System',
      'erp system': 'ERP / Business System',
      'erp': 'ERP / Business System',
      'custom-software': 'AI & Custom Software',
      'ai solution': 'AI Solution',
      'ai': 'AI Solution',
      'other': 'Other / Custom Solution'
    };
    return (this.loc.isRtl() ? mapAr : mapEn)[key] ?? type;
  }

  categoryLabel(category: string | null | undefined): string {
    if (!category) return '';
    const mapAr: Record<string, string> = {
      Web: 'تطبيقات ويب',
      Mobile: 'تطبيقات موبايل',
      AI: 'ذكاء اصطناعي',
      SaaS: 'منصات SaaS',
      ERP: 'أنظمة ERP'
    };
    return this.loc.isRtl() ? (mapAr[category] ?? category) : category;
  }

  notificationTypeLabel(type: string | null | undefined): string {
    if (!type) return this.t('typeSystem');
    if (type.includes('ProjectRequest')) return this.t('typeProjectRequest');
    if (type.includes('ContactMessage')) return this.t('typeContactMessage');
    return this.t('typeSystem');
  }
}
