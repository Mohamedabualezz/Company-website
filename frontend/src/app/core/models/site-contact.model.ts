export interface SiteContactSettings {
  email: string;
  phone: string;
  emails: string[];
  phones: string[];
  workingHoursAr: string;
  workingHoursEn: string;
  whatsAppUrl?: string | null;
  facebookUrl?: string | null;
  instagramUrl?: string | null;
  whatsAppUrls: string[];
  facebookUrls: string[];
  instagramUrls: string[];
  updatedAtUtc?: string | null;
}

export interface UpdateSiteContactSettingsDto {
  email?: string;
  phone?: string;
  emails: string[];
  phones: string[];
  workingHoursAr: string;
  workingHoursEn: string;
  whatsAppUrl?: string | null;
  facebookUrl?: string | null;
  instagramUrl?: string | null;
  whatsAppUrls: string[];
  facebookUrls: string[];
  instagramUrls: string[];
}
