export interface SiteHeroSettings {
  backgroundImageUrl: string;
  backgroundVideoUrl: string | null;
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
  // Home page section titles (editable from Hero Settings)
  servicesTagAr: string;
  servicesTagEn: string;
  servicesTitleAr: string;
  servicesTitleEn: string;
  servicesTitleHighlightAr: string;
  servicesTitleHighlightEn: string;
  servicesSubtitleAr: string;
  servicesSubtitleEn: string;
  methodologyTagAr: string;
  methodologyTagEn: string;
  methodologyTitleAr: string;
  methodologyTitleEn: string;
  methodologyTitleHighlightAr: string;
  methodologyTitleHighlightEn: string;
  methodologySubtitleAr: string;
  methodologySubtitleEn: string;
  projectsTagAr: string;
  projectsTagEn: string;
  projectsTitleAr: string;
  projectsTitleEn: string;
  projectsSubtitleAr: string;
  projectsSubtitleEn: string;
  aboutTagAr: string;
  aboutTagEn: string;
  aboutTitleAr: string;
  aboutTitleEn: string;
  aboutSubtitleAr: string;
  aboutSubtitleEn: string;
  ctaTitleAr: string;
  ctaTitleEn: string;
  ctaSubtitleAr: string;
  ctaSubtitleEn: string;
  ctaButtonAr: string;
  ctaButtonEn: string;
  // Public page & navbar visibility flags (Home is always visible)
  showServices: boolean;
  showProjects: boolean;
  showClients: boolean;
  showPartners: boolean;
  showFounders: boolean;
  showContact: boolean;
  homeSectionsJson?: string | null;
  updatedAtUtc: string | null;
}

export type UpdateSiteHeroSettingsDto = Omit<SiteHeroSettings, 'updatedAtUtc'>;

export interface UploadHeroBackgroundResponse {
  imageUrl: string;
  relativeUrl: string;
  fileName: string;
}

export interface UploadHeroVideoResponse {
  videoUrl: string;
  relativeUrl: string;
  fileName: string;
}
