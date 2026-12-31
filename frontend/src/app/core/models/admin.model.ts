// ==============================================================================
// INVOX ADMIN & FOUNDER AUTH DATA MODELS
// ==============================================================================
import { ClientMessage } from './client-portal.model';

export interface LoginRequest {
  identifier?: string;
  email?: string;
  password: string;
}

export interface UserInfo {
  id: string;
  email: string;
  phoneNumber?: string | null;
  fullName: string;
  role: string;
  mustChangePassword?: boolean;
  isActive?: boolean;
  lastLoginAtUtc?: string | null;
  createdAtUtc?: string;
}

export interface ChangePasswordRequest {
  currentPassword: string;
  newPassword: string;
  confirmNewPassword: string;
}

export interface ChangeEmailRequest {
  newEmail: string;
  currentPassword: string;
}

export interface UpdateProfileRequest {
  fullName: string;
  phoneNumber?: string | null;
}

export interface AuthResponse {
  accessToken: string;
  tokenType: string;
  expiresAtUtc: string;
  user: UserInfo;
}

export interface AdminAccount {
  id: string;
  email: string;
  phoneNumber?: string | null;
  fullName: string;
  role: string;
  isActive: boolean;
  isPrimary: boolean;
  lastLoginAtUtc?: string | null;
  createdAtUtc: string;
}

export interface CreateAdminAccountRequest {
  fullName: string;
  email: string;
  phoneNumber?: string | null;
  password: string;
  confirmPassword: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface DashboardMetrics {
  totalProjectRequests: number;
  newProjectRequests: number;
  inReviewProjectRequests: number;
  totalContactMessages: number;
  unreadContactMessages: number;
  unreadClientMessages: number;
  publishedProjects: number;
  unreadNotifications: number;
  recentProjectRequests: AdminProjectRequest[];
  recentContactMessages: AdminContactMessage[];
}

export type ProjectRequestStatus = 'New' | 'InReview' | 'Contacted' | 'InProgress' | 'Completed' | 'Archived';

export interface AdminProjectRequest {
  id: string;
  referenceNumber: string;
  projectType: string;
  projectScope: string;
  complexity: string;
  projectDescription: string;
  selectedFeatures: string[];
  fullName: string;
  companyName?: string | null;
  email: string;
  phone: string;
  status: ProjectRequestStatus | string;
  clientId?: string | null;
  isReturningClient?: boolean;
  createdAtUtc: string;
  updatedAtUtc?: string | null;
}

export interface ProjectRequestFilter {
  page?: number;
  pageSize?: number;
  status?: string;
  search?: string;
  sortBy?: string;
  sortOrder?: 'asc' | 'desc' | string;
}

export type ContactMessageStatus = 'Unread' | 'Read' | 'Replied' | 'Archived';

export interface AdminContactMessage {
  id: string;
  fullName: string;
  email: string;
  phone?: string | null;
  subject: string;
  message: string;
  status: ContactMessageStatus | string;
  createdAtUtc: string;
  updatedAtUtc?: string | null;
}

export interface ContactMessageFilter {
  page?: number;
  pageSize?: number;
  status?: string;
  search?: string;
  sortBy?: string;
  sortOrder?: 'asc' | 'desc' | string;
}

export interface AdminNotification {
  id: string;
  title: string;
  message: string;
  notificationType: string;
  relatedEntityId?: string | null;
  createdAtUtc: string;
  isRead: boolean;
  readAtUtc?: string | null;
}

export interface NotificationFilter {
  page?: number;
  pageSize?: number;
  unreadOnly?: boolean;
}

export interface AdminPortfolioProject {
  id: string;
  title: string;
  slug: string;
  shortDescription: string;
  description: string;
  category: string;
  technologies: string[];
  thumbnailUrl: string;
  galleryImages?: string[];
  projectUrl?: string | null;
  isFeatured: boolean;
  displayOrder: number;
  isPublished: boolean;
  createdAtUtc: string;
  updatedAtUtc?: string | null;
}

export interface AdminPortfolioFilter {
  page?: number;
  pageSize?: number;
  category?: string;
  isPublished?: boolean;
  search?: string;
}

export interface CreatePortfolioProjectDto {
  title: string;
  slug: string;
  shortDescription: string;
  description: string;
  category: string;
  technologies: string[];
  thumbnailUrl: string;
  galleryImages: string[];
  projectUrl?: string | null;
  isFeatured: boolean;
  displayOrder: number;
  isPublished: boolean;
}

export interface UpdatePortfolioProjectDto {
  title: string;
  slug: string;
  shortDescription: string;
  description: string;
  category: string;
  technologies: string[];
  thumbnailUrl: string;
  galleryImages: string[];
  projectUrl?: string | null;
  isFeatured: boolean;
  displayOrder: number;
  isPublished: boolean;
}

export interface RealtimeNotificationPayload {
  id: string;
  title: string;
  message: string;
  notificationType: string;
  relatedEntityId?: string | null;
  createdAtUtc: string;
}

// ==============================================================================
// CLIENT MANAGEMENT DATA MODELS
// ==============================================================================

export interface AdminClientListItem {
  id: string;
  fullName: string;
  email: string;
  phone: string;
  companyName?: string | null;
  avatarUrl?: string | null;
  totalRequests: number;
  unreadMessagesCount?: number;
  isReturning: boolean;
  clientType: 'New Client' | 'Returning Client';
  createdAtUtc: string;
  lastRequestDateUtc?: string | null;
}

export interface AdminClientRequestSummary {
  id: string;
  referenceNumber: string;
  projectType: string;
  projectScope: string;
  complexity: string;
  status: string;
  isReturningClient: boolean;
  createdAtUtc: string;
}

export interface AdminClientNote {
  id: string;
  clientId: string;
  content: string;
  authorEmail?: string | null;
  createdAtUtc: string;
}

export interface AdminClientDetail {
  id: string;
  fullName: string;
  email: string;
  phone: string;
  companyName?: string | null;
  avatarUrl?: string | null;
  totalRequests: number;
  unreadMessagesCount?: number;
  isReturning: boolean;
  clientType: 'New Client' | 'Returning Client';
  createdAtUtc: string;
  requests: AdminClientRequestSummary[];
  notes: AdminClientNote[];
  messages: ClientMessage[];
}

export interface CreateClientNoteRequest {
  content: string;
}

export interface UpdateClientDto {
  fullName: string;
  phone: string;
  companyName?: string | null;
}

export interface ClientFilter {
  page?: number;
  pageSize?: number;
  search?: string;
  clientType?: string;
  sortOrder?: 'asc' | 'desc' | string;
}
