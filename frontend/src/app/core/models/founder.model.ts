export interface FounderProfile {
  id: string;
  nameAr: string;
  nameEn: string;
  roleAr: string;
  roleEn: string;
  bioAr: string | null;
  bioEn: string | null;
  educationAr: string | null;
  educationEn: string | null;
  photoUrl: string | null;
  portfolioUrl: string | null;
  phone: string | null;
  email: string | null;
  whatsAppUrl: string | null;
  linkedInUrl: string | null;
  gitHubUrl: string | null;
  displayOrder: number;
  isPublished: boolean;
  createdAtUtc: string;
  updatedAtUtc: string | null;
}

export interface UpsertFounderProfileDto {
  nameAr: string;
  nameEn: string;
  roleAr: string;
  roleEn: string;
  bioAr: string | null;
  bioEn: string | null;
  educationAr: string | null;
  educationEn: string | null;
  photoUrl: string | null;
  portfolioUrl: string | null;
  phone: string | null;
  email: string | null;
  whatsAppUrl: string | null;
  linkedInUrl: string | null;
  gitHubUrl: string | null;
  displayOrder: number;
  isPublished: boolean;
}

export interface UploadFounderPhotoResponse {
  photoUrl: string;
  relativeUrl: string;
  fileName: string;
}
