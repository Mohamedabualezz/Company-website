export interface ShowcaseClient {
  id: string;
  name: string;
  description?: string | null;
  logoUrl: string;
  websiteUrl?: string | null;
  displayOrder: number;
  isPublished: boolean;
  createdAtUtc: string;
  updatedAtUtc?: string | null;
}

export interface UpsertShowcaseClientDto {
  name: string;
  description?: string | null;
  logoUrl: string;
  websiteUrl?: string | null;
  displayOrder: number;
  isPublished: boolean;
}
