export interface Partner {
  id: string;
  name: string;
  tagAr?: string | null;
  tagEn?: string | null;
  description?: string | null;
  logoUrl: string;
  displayOrder: number;
  isPublished: boolean;
  createdAtUtc: string;
  updatedAtUtc?: string | null;
}

export interface UpsertPartnerDto {
  name: string;
  tagAr?: string | null;
  tagEn?: string | null;
  description?: string | null;
  logoUrl: string;
  displayOrder: number;
  isPublished: boolean;
}
