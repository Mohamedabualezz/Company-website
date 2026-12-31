export interface ClientAuthConfig {
  googleEnabled: boolean;
  googleClientId?: string | null;
}

export interface ClientProfile {
  clientId: string;
  userId: string;
  fullName: string;
  email: string;
  phone: string;
  companyName?: string | null;
  avatarUrl?: string | null;
  hasPassword: boolean;
  emailConfirmed?: boolean;
  hasPendingHistoryLink?: boolean;
  unreadMessagesCount: number;
  createdAtUtc: string;
}

export interface ClientAuthResponse {
  accessToken: string;
  tokenType: string;
  expiresAtUtc: string;
  profile: ClientProfile;
}

export interface UnifiedLoginResponse {
  accountType: 'Client' | 'Founder' | string;
  founderAuth?: import('./admin.model').AuthResponse | null;
  clientAuth?: ClientAuthResponse | null;
}

export interface ClientRegisterRequest {
  fullName: string;
  email: string;
  phone: string;
  companyName?: string | null;
  password: string;
}

export interface ClientLoginRequest {
  identifier?: string;
  email?: string;
  password: string;
}

export interface UpdateClientProfileDto {
  fullName: string;
  phone: string;
  companyName?: string | null;
}

export interface ClientChangePasswordRequest {
  currentPassword?: string;
  newPassword: string;
}

export interface ClientProjectSummary {
  id: string;
  referenceNumber: string;
  projectType: string;
  projectScope: string;
  complexity: string;
  projectDescription: string;
  selectedFeatures: string[];
  status: string;
  createdAtUtc: string;
  updatedAtUtc?: string | null;
}

export interface CreateClientProjectRequest {
  projectType: string;
  projectScope?: string | null;
  complexity?: string | null;
  projectDescription?: string | null;
  customServiceTitle?: string | null;
  selectedFeatures?: string[];
  phone?: string | null;
}

export interface ClientMessage {
  id: string;
  clientId: string;
  projectRequestId?: string | null;
  senderRole: 'Client' | 'Admin' | string;
  senderName: string;
  subject?: string | null;
  body: string;
  isReadByAdmin: boolean;
  isReadByClient: boolean;
  createdAtUtc: string;
}

export interface SendClientMessageRequest {
  subject?: string | null;
  body: string;
  projectRequestId?: string | null;
}

export interface GoogleExchangeResponse {
  returnUrl: string;
  clientAuth: ClientAuthResponse;
}

export interface PasswordResetGenericResponse {
  accepted: boolean;
  resendCooldownSeconds: number;
  message: string;
}

export interface PasswordResetVerifyResponse {
  resetToken: string;
  expiresAtUtc: string;
  message: string;
}

export interface PasswordResetConfirmRequest {
  email: string;
  resetToken: string;
  newPassword: string;
  confirmPassword: string;
}
