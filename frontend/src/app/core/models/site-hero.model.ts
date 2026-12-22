export interface SiteHeroSettings {
  backgroundImageUrl: string;
  overlayOpacity: number;
  eyebrowAr: string;
  eyebrowEn: string;
  titleAr: string;
  titleEn: string;
  subtitleAr: string;
  subtitleEn: string;
  primaryCtaAr: string;
  primaryCtaEn: string;
  secondaryCtaAr: string;
  secondaryCtaEn: string;
  highlight1Ar: string;
  highlight1En: string;
  highlight2Ar: string;
  highlight2En: string;
  highlight3Ar: string;
  highlight3En: string;
  highlight4Ar: string;
  highlight4En: string;
  updatedAtUtc: string | null;
}

export type UpdateSiteHeroSettingsDto = Omit<SiteHeroSettings, 'updatedAtUtc'>;

export interface UploadHeroBackgroundResponse {
  imageUrl: string;
  relativeUrl: string;
  fileName: string;
}
