export interface EditableServiceCard {
  id: 'web' | 'mobile' | 'ai' | 'saas' | 'erp' | string;
  tagAr: string;
  tagEn: string;
  titleAr: string;
  titleEn: string;
  descriptionAr: string;
  descriptionEn: string;
  actionLabelAr: string;
  actionLabelEn: string;
  isVisible?: boolean;
}

export interface EditableServicePageItem {
  id: 'web' | 'mobile' | 'ai' | 'saas' | 'erp' | string;
  categoryAr: string;
  categoryEn: string;
  titleAr: string;
  titleEn: string;
  descriptionAr: string;
  descriptionEn: string;
  highlightsAr: string[];
  highlightsEn: string[];
  capabilitiesAr: string[];
  capabilitiesEn: string[];
  requestBtnAr: string;
  requestBtnEn: string;
  isVisible: boolean;
}

export interface EditableErpModuleItem {
  code: string;
  titleAr: string;
  titleEn: string;
  subtitleAr: string;
  subtitleEn: string;
  descAr: string;
  descEn: string;
  isVisible: boolean;
}

export interface EditableMethodologyStage {
  step: string;
  phaseAr: string;
  phaseEn: string;
  titleAr: string;
  titleEn: string;
  descAr: string;
  descEn: string;
  deliverableAr: string;
  deliverableEn: string;
  calloutAr: string;
  calloutEn: string;
  deliverableIcon: 'doc' | 'layout' | 'code' | 'rocket' | 'chart';
  calloutIcon: 'target' | 'pen' | 'code' | 'flask' | 'trending';
}

export interface EditableAssuranceItem {
  icon: 'code' | 'clock' | 'shield' | string;
  titleAr: string;
  titleEn: string;
}

export interface EditableAboutPillar {
  num: string;
  icon: 'compass' | 'trending' | 'handshake' | string;
  titleAr: string;
  titleEn: string;
  descAr: string;
  descEn: string;
}

export interface EditableMarqueeItem {
  textAr: string;
  textEn: string;
}

export interface HomeSectionsContent {
  // Services cards & bottom custom CTA strip
  servicesCards: EditableServiceCard[];
  servicesCustomCtaAr: string;
  servicesCustomCtaEn: string;
  servicesCustomBtnAr: string;
  servicesCustomBtnEn: string;

  // Methodology stages
  methodologyStages: EditableMethodologyStage[];

  // About INVOX assurances & pillars
  aboutAssurancesHeadingAr: string;
  aboutAssurancesHeadingEn: string;
  aboutAssurances: EditableAssuranceItem[];
  aboutPillars: EditableAboutPillar[];

  // Partners header
  partnersTitleAr: string;
  partnersTitleHighlightAr: string;
  partnersTitleEn: string;
  partnersTitleHighlightEn: string;
  partnersSubtitleAr: string;
  partnersSubtitleEn: string;

  // Bottom CTA microcopy
  ctaMicrocopyAr: string;
  ctaMicrocopyEn: string;

  // Hero reassuring microcopy
  heroMicrocopyAr: string;
  heroMicrocopyEn: string;

  // Hero announcement banner (rendered strictly inside the Hero section)
  heroBannerEnabled: boolean;
  heroBannerTextAr: string;
  heroBannerTextEn: string;
  heroBannerColor: string;

  // Slim infinite marquee strip between Projects and Services
  featuresMarqueeEnabled: boolean;
  featuresMarqueeItems: EditableMarqueeItem[];

  // Full /services page content (controlled from Homepage Sections Hub)
  servicesPageTagAr: string;
  servicesPageTagEn: string;
  servicesPageTitleAr: string;
  servicesPageTitleEn: string;
  servicesPageSubtitleAr: string;
  servicesPageSubtitleEn: string;
  servicesPageItems: EditableServicePageItem[];
  servicesPageShowErpModules: boolean;
  servicesPageErpBadgeAr: string;
  servicesPageErpBadgeEn: string;
  servicesPageErpTitleAr: string;
  servicesPageErpTitleEn: string;
  servicesPageErpSubtitleAr: string;
  servicesPageErpSubtitleEn: string;
  servicesPageErpModules: EditableErpModuleItem[];
  servicesPageCtaTitleAr: string;
  servicesPageCtaTitleEn: string;
  servicesPageCtaSubtitleAr: string;
  servicesPageCtaSubtitleEn: string;
  servicesPageCtaBtnAr: string;
  servicesPageCtaBtnEn: string;

  // /projects page copy
  projectsPageTagAr: string;
  projectsPageTagEn: string;
  projectsPageTitleAr: string;
  projectsPageTitleEn: string;
  projectsPageSubtitleAr: string;
  projectsPageSubtitleEn: string;
  projectsPageFilterAllAr: string;
  projectsPageFilterAllEn: string;
  projectsPageFilterWebAr: string;
  projectsPageFilterWebEn: string;
  projectsPageFilterMobileAr: string;
  projectsPageFilterMobileEn: string;
  projectsPageFilterAiAr: string;
  projectsPageFilterAiEn: string;
  projectsPageFilterSaasAr: string;
  projectsPageFilterSaasEn: string;
  projectsPageFilterErpAr: string;
  projectsPageFilterErpEn: string;
  projectsPageViewBtnAr: string;
  projectsPageViewBtnEn: string;
  projectsPageEmptyTitleAr: string;
  projectsPageEmptyTitleEn: string;
  projectsPageEmptyDescAr: string;
  projectsPageEmptyDescEn: string;

  // /clients page copy
  clientsPageTagAr: string;
  clientsPageTagEn: string;
  clientsPageTitleAr: string;
  clientsPageTitleEn: string;
  clientsPageSubtitleAr: string;
  clientsPageSubtitleEn: string;
  clientsPageEmptyTitleAr: string;
  clientsPageEmptyTitleEn: string;
  clientsPageEmptyDescAr: string;
  clientsPageEmptyDescEn: string;
  clientsPageVisitBtnAr: string;
  clientsPageVisitBtnEn: string;

  // /founders page copy
  foundersPageTagAr: string;
  foundersPageTagEn: string;
  foundersPageTitleAr: string;
  foundersPageTitleEn: string;
  foundersPageSubtitleAr: string;
  foundersPageSubtitleEn: string;
  foundersPageEmptyTitleAr: string;
  foundersPageEmptyTitleEn: string;
  foundersPageEmptyDescAr: string;
  foundersPageEmptyDescEn: string;
  foundersPageEducationLabelAr: string;
  foundersPageEducationLabelEn: string;
  foundersPagePortfolioBtnAr: string;
  foundersPagePortfolioBtnEn: string;

  // /contact page copy
  contactPageTagAr: string;
  contactPageTagEn: string;
  contactPageTitleAr: string;
  contactPageTitleEn: string;
  contactPageSubtitleAr: string;
  contactPageSubtitleEn: string;
  contactPageChannelsTitleAr: string;
  contactPageChannelsTitleEn: string;
  contactPageChannelsDescAr: string;
  contactPageChannelsDescEn: string;
  contactPageConsultBadgeAr: string;
  contactPageConsultBadgeEn: string;
  contactPageConsultTitleAr: string;
  contactPageConsultTitleEn: string;
  contactPageConsultDescAr: string;
  contactPageConsultDescEn: string;
  contactPageBuilderBadgeAr: string;
  contactPageBuilderBadgeEn: string;
  contactPageBuilderTitleAr: string;
  contactPageBuilderTitleEn: string;
  contactPageBuilderDescAr: string;
  contactPageBuilderDescEn: string;
  contactPageBuilderBtnAr: string;
  contactPageBuilderBtnEn: string;
  contactPageFormTitleAr: string;
  contactPageFormTitleEn: string;
  contactPageFormDescAr: string;
  contactPageFormDescEn: string;
  contactPageFormBtnAr: string;
  contactPageFormBtnEn: string;
}

export const EMPTY_HOME_SECTIONS: HomeSectionsContent = {
  servicesCards: [],
  servicesCustomCtaAr: '',
  servicesCustomCtaEn: '',
  servicesCustomBtnAr: '',
  servicesCustomBtnEn: '',

  methodologyStages: [],

  aboutAssurancesHeadingAr: '',
  aboutAssurancesHeadingEn: '',
  aboutAssurances: [],
  aboutPillars: [],

  partnersTitleAr: '',
  partnersTitleHighlightAr: '',
  partnersTitleEn: '',
  partnersTitleHighlightEn: '',
  partnersSubtitleAr: '',
  partnersSubtitleEn: '',

  ctaMicrocopyAr: '',
  ctaMicrocopyEn: '',

  heroMicrocopyAr: '',
  heroMicrocopyEn: '',

  heroBannerEnabled: false,
  heroBannerTextAr: '',
  heroBannerTextEn: '',
  heroBannerColor: '#E63946',

  featuresMarqueeEnabled: true,
  featuresMarqueeItems: [],

  servicesPageTagAr: '',
  servicesPageTagEn: '',
  servicesPageTitleAr: '',
  servicesPageTitleEn: '',
  servicesPageSubtitleAr: '',
  servicesPageSubtitleEn: '',
  servicesPageItems: [],
  servicesPageShowErpModules: true,
  servicesPageErpBadgeAr: '',
  servicesPageErpBadgeEn: '',
  servicesPageErpTitleAr: '',
  servicesPageErpTitleEn: '',
  servicesPageErpSubtitleAr: '',
  servicesPageErpSubtitleEn: '',
  servicesPageErpModules: [],
  servicesPageCtaTitleAr: '',
  servicesPageCtaTitleEn: '',
  servicesPageCtaSubtitleAr: '',
  servicesPageCtaSubtitleEn: '',
  servicesPageCtaBtnAr: '',
  servicesPageCtaBtnEn: '',

  projectsPageTagAr: '',
  projectsPageTagEn: '',
  projectsPageTitleAr: '',
  projectsPageTitleEn: '',
  projectsPageSubtitleAr: '',
  projectsPageSubtitleEn: '',
  projectsPageFilterAllAr: '',
  projectsPageFilterAllEn: '',
  projectsPageFilterWebAr: '',
  projectsPageFilterWebEn: '',
  projectsPageFilterMobileAr: '',
  projectsPageFilterMobileEn: '',
  projectsPageFilterAiAr: '',
  projectsPageFilterAiEn: '',
  projectsPageFilterSaasAr: '',
  projectsPageFilterSaasEn: '',
  projectsPageFilterErpAr: '',
  projectsPageFilterErpEn: '',
  projectsPageViewBtnAr: '',
  projectsPageViewBtnEn: '',
  projectsPageEmptyTitleAr: '',
  projectsPageEmptyTitleEn: '',
  projectsPageEmptyDescAr: '',
  projectsPageEmptyDescEn: '',

  clientsPageTagAr: '',
  clientsPageTagEn: '',
  clientsPageTitleAr: '',
  clientsPageTitleEn: '',
  clientsPageSubtitleAr: '',
  clientsPageSubtitleEn: '',
  clientsPageEmptyTitleAr: '',
  clientsPageEmptyTitleEn: '',
  clientsPageEmptyDescAr: '',
  clientsPageEmptyDescEn: '',
  clientsPageVisitBtnAr: '',
  clientsPageVisitBtnEn: '',

  foundersPageTagAr: '',
  foundersPageTagEn: '',
  foundersPageTitleAr: '',
  foundersPageTitleEn: '',
  foundersPageSubtitleAr: '',
  foundersPageSubtitleEn: '',
  foundersPageEmptyTitleAr: '',
  foundersPageEmptyTitleEn: '',
  foundersPageEmptyDescAr: '',
  foundersPageEmptyDescEn: '',
  foundersPageEducationLabelAr: '',
  foundersPageEducationLabelEn: '',
  foundersPagePortfolioBtnAr: '',
  foundersPagePortfolioBtnEn: '',

  contactPageTagAr: '',
  contactPageTagEn: '',
  contactPageTitleAr: '',
  contactPageTitleEn: '',
  contactPageSubtitleAr: '',
  contactPageSubtitleEn: '',
  contactPageChannelsTitleAr: '',
  contactPageChannelsTitleEn: '',
  contactPageChannelsDescAr: '',
  contactPageChannelsDescEn: '',
  contactPageConsultBadgeAr: '',
  contactPageConsultBadgeEn: '',
  contactPageConsultTitleAr: '',
  contactPageConsultTitleEn: '',
  contactPageConsultDescAr: '',
  contactPageConsultDescEn: '',
  contactPageBuilderBadgeAr: '',
  contactPageBuilderBadgeEn: '',
  contactPageBuilderTitleAr: '',
  contactPageBuilderTitleEn: '',
  contactPageBuilderDescAr: '',
  contactPageBuilderDescEn: '',
  contactPageBuilderBtnAr: '',
  contactPageBuilderBtnEn: '',
  contactPageFormTitleAr: '',
  contactPageFormTitleEn: '',
  contactPageFormDescAr: '',
  contactPageFormDescEn: '',
  contactPageFormBtnAr: '',
  contactPageFormBtnEn: ''
};

export function cloneEmptyHomeSections(): HomeSectionsContent {
  return JSON.parse(JSON.stringify(EMPTY_HOME_SECTIONS)) as HomeSectionsContent;
}

function str(value: unknown): string {
  return typeof value === 'string' ? value.trim() : '';
}

function strArray(value: unknown): string[] {
  return Array.isArray(value)
    ? value.filter((item): item is string => typeof item === 'string')
    : [];
}

/**
 * Strictly parses persisted HomeSectionsJson without filling empty or missing fields with defaults.
 */
export function parseHomeSectionsJson(raw?: string | null): HomeSectionsContent {
  const base = cloneEmptyHomeSections();
  if (!raw || !raw.trim()) {
    return base;
  }

  try {
    const parsed = JSON.parse(raw) as Partial<HomeSectionsContent>;
    if (!parsed || typeof parsed !== 'object') {
      return base;
    }

    return {
      servicesCards: Array.isArray(parsed.servicesCards)
        ? parsed.servicesCards
            .filter(c => c && typeof c === 'object')
            .map(c => ({
              id: str(c.id),
              tagAr: str(c.tagAr),
              tagEn: str(c.tagEn),
              titleAr: str(c.titleAr),
              titleEn: str(c.titleEn),
              descriptionAr: str(c.descriptionAr),
              descriptionEn: str(c.descriptionEn),
              actionLabelAr: str(c.actionLabelAr),
              actionLabelEn: str(c.actionLabelEn),
              isVisible: c.isVisible !== false
            }))
        : [],
      servicesCustomCtaAr: str(parsed.servicesCustomCtaAr),
      servicesCustomCtaEn: str(parsed.servicesCustomCtaEn),
      servicesCustomBtnAr: str(parsed.servicesCustomBtnAr),
      servicesCustomBtnEn: str(parsed.servicesCustomBtnEn),

      methodologyStages: Array.isArray(parsed.methodologyStages)
        ? parsed.methodologyStages
            .filter(s => s && typeof s === 'object')
            .map(s => ({
              step: str(s.step),
              phaseAr: str(s.phaseAr),
              phaseEn: str(s.phaseEn),
              titleAr: str(s.titleAr),
              titleEn: str(s.titleEn),
              descAr: str(s.descAr),
              descEn: str(s.descEn),
              deliverableAr: str(s.deliverableAr),
              deliverableEn: str(s.deliverableEn),
              calloutAr: str(s.calloutAr),
              calloutEn: str(s.calloutEn),
              deliverableIcon: s.deliverableIcon || 'doc',
              calloutIcon: s.calloutIcon || 'target'
            }))
        : [],

      aboutAssurancesHeadingAr: str(parsed.aboutAssurancesHeadingAr),
      aboutAssurancesHeadingEn: str(parsed.aboutAssurancesHeadingEn),
      aboutAssurances: Array.isArray(parsed.aboutAssurances)
        ? parsed.aboutAssurances
            .filter(a => a && typeof a === 'object')
            .map(a => ({
              icon: str(a.icon) || 'shield',
              titleAr: str(a.titleAr),
              titleEn: str(a.titleEn)
            }))
        : [],
      aboutPillars: Array.isArray(parsed.aboutPillars)
        ? parsed.aboutPillars
            .filter(p => p && typeof p === 'object')
            .map(p => ({
              num: str(p.num),
              icon: str(p.icon) || 'compass',
              titleAr: str(p.titleAr),
              titleEn: str(p.titleEn),
              descAr: str(p.descAr),
              descEn: str(p.descEn)
            }))
        : [],

      partnersTitleAr: str(parsed.partnersTitleAr),
      partnersTitleHighlightAr: str(parsed.partnersTitleHighlightAr),
      partnersTitleEn: str(parsed.partnersTitleEn),
      partnersTitleHighlightEn: str(parsed.partnersTitleHighlightEn),
      partnersSubtitleAr: str(parsed.partnersSubtitleAr),
      partnersSubtitleEn: str(parsed.partnersSubtitleEn),

      ctaMicrocopyAr: str(parsed.ctaMicrocopyAr),
      ctaMicrocopyEn: str(parsed.ctaMicrocopyEn),

      heroMicrocopyAr: str(parsed.heroMicrocopyAr),
      heroMicrocopyEn: str(parsed.heroMicrocopyEn),

      heroBannerEnabled: parsed.heroBannerEnabled === true,
      heroBannerTextAr: str(parsed.heroBannerTextAr),
      heroBannerTextEn: str(parsed.heroBannerTextEn),
      heroBannerColor: typeof parsed.heroBannerColor === 'string' && /^#[0-9a-fA-F]{6}$/.test(parsed.heroBannerColor.trim())
        ? parsed.heroBannerColor.trim()
        : '#E63946',

      featuresMarqueeEnabled: parsed.featuresMarqueeEnabled !== false,
      featuresMarqueeItems: Array.isArray(parsed.featuresMarqueeItems)
        ? parsed.featuresMarqueeItems
            .filter(item => item && typeof item === 'object')
            .map(item => ({
              textAr: str(item.textAr),
              textEn: str(item.textEn)
            }))
        : [],

      servicesPageTagAr: str(parsed.servicesPageTagAr),
      servicesPageTagEn: str(parsed.servicesPageTagEn),
      servicesPageTitleAr: str(parsed.servicesPageTitleAr),
      servicesPageTitleEn: str(parsed.servicesPageTitleEn),
      servicesPageSubtitleAr: str(parsed.servicesPageSubtitleAr),
      servicesPageSubtitleEn: str(parsed.servicesPageSubtitleEn),
      servicesPageItems: Array.isArray(parsed.servicesPageItems)
        ? parsed.servicesPageItems
            .filter(item => item && typeof item === 'object')
            .map(item => ({
              id: str(item.id),
              categoryAr: str(item.categoryAr),
              categoryEn: str(item.categoryEn),
              titleAr: str(item.titleAr),
              titleEn: str(item.titleEn),
              descriptionAr: str(item.descriptionAr),
              descriptionEn: str(item.descriptionEn),
              highlightsAr: strArray(item.highlightsAr),
              highlightsEn: strArray(item.highlightsEn),
              capabilitiesAr: strArray(item.capabilitiesAr),
              capabilitiesEn: strArray(item.capabilitiesEn),
              requestBtnAr: str(item.requestBtnAr),
              requestBtnEn: str(item.requestBtnEn),
              isVisible: item.isVisible !== false
            }))
        : [],
      servicesPageShowErpModules: parsed.servicesPageShowErpModules !== false,
      servicesPageErpBadgeAr: str(parsed.servicesPageErpBadgeAr),
      servicesPageErpBadgeEn: str(parsed.servicesPageErpBadgeEn),
      servicesPageErpTitleAr: str(parsed.servicesPageErpTitleAr),
      servicesPageErpTitleEn: str(parsed.servicesPageErpTitleEn),
      servicesPageErpSubtitleAr: str(parsed.servicesPageErpSubtitleAr),
      servicesPageErpSubtitleEn: str(parsed.servicesPageErpSubtitleEn),
      servicesPageErpModules: Array.isArray(parsed.servicesPageErpModules)
        ? parsed.servicesPageErpModules
            .filter(mod => mod && typeof mod === 'object')
            .map(mod => ({
              code: str(mod.code),
              titleAr: str(mod.titleAr),
              titleEn: str(mod.titleEn),
              subtitleAr: str(mod.subtitleAr),
              subtitleEn: str(mod.subtitleEn),
              descAr: str(mod.descAr),
              descEn: str(mod.descEn),
              isVisible: mod.isVisible !== false
            }))
        : [],
      servicesPageCtaTitleAr: str(parsed.servicesPageCtaTitleAr),
      servicesPageCtaTitleEn: str(parsed.servicesPageCtaTitleEn),
      servicesPageCtaSubtitleAr: str(parsed.servicesPageCtaSubtitleAr),
      servicesPageCtaSubtitleEn: str(parsed.servicesPageCtaSubtitleEn),
      servicesPageCtaBtnAr: str(parsed.servicesPageCtaBtnAr),
      servicesPageCtaBtnEn: str(parsed.servicesPageCtaBtnEn),

      projectsPageTagAr: str(parsed.projectsPageTagAr),
      projectsPageTagEn: str(parsed.projectsPageTagEn),
      projectsPageTitleAr: str(parsed.projectsPageTitleAr),
      projectsPageTitleEn: str(parsed.projectsPageTitleEn),
      projectsPageSubtitleAr: str(parsed.projectsPageSubtitleAr),
      projectsPageSubtitleEn: str(parsed.projectsPageSubtitleEn),
      projectsPageFilterAllAr: str(parsed.projectsPageFilterAllAr),
      projectsPageFilterAllEn: str(parsed.projectsPageFilterAllEn),
      projectsPageFilterWebAr: str(parsed.projectsPageFilterWebAr),
      projectsPageFilterWebEn: str(parsed.projectsPageFilterWebEn),
      projectsPageFilterMobileAr: str(parsed.projectsPageFilterMobileAr),
      projectsPageFilterMobileEn: str(parsed.projectsPageFilterMobileEn),
      projectsPageFilterAiAr: str(parsed.projectsPageFilterAiAr),
      projectsPageFilterAiEn: str(parsed.projectsPageFilterAiEn),
      projectsPageFilterSaasAr: str(parsed.projectsPageFilterSaasAr),
      projectsPageFilterSaasEn: str(parsed.projectsPageFilterSaasEn),
      projectsPageFilterErpAr: str(parsed.projectsPageFilterErpAr),
      projectsPageFilterErpEn: str(parsed.projectsPageFilterErpEn),
      projectsPageViewBtnAr: str(parsed.projectsPageViewBtnAr),
      projectsPageViewBtnEn: str(parsed.projectsPageViewBtnEn),
      projectsPageEmptyTitleAr: str(parsed.projectsPageEmptyTitleAr),
      projectsPageEmptyTitleEn: str(parsed.projectsPageEmptyTitleEn),
      projectsPageEmptyDescAr: str(parsed.projectsPageEmptyDescAr),
      projectsPageEmptyDescEn: str(parsed.projectsPageEmptyDescEn),

      clientsPageTagAr: str(parsed.clientsPageTagAr),
      clientsPageTagEn: str(parsed.clientsPageTagEn),
      clientsPageTitleAr: str(parsed.clientsPageTitleAr),
      clientsPageTitleEn: str(parsed.clientsPageTitleEn),
      clientsPageSubtitleAr: str(parsed.clientsPageSubtitleAr),
      clientsPageSubtitleEn: str(parsed.clientsPageSubtitleEn),
      clientsPageEmptyTitleAr: str(parsed.clientsPageEmptyTitleAr),
      clientsPageEmptyTitleEn: str(parsed.clientsPageEmptyTitleEn),
      clientsPageEmptyDescAr: str(parsed.clientsPageEmptyDescAr),
      clientsPageEmptyDescEn: str(parsed.clientsPageEmptyDescEn),
      clientsPageVisitBtnAr: str(parsed.clientsPageVisitBtnAr),
      clientsPageVisitBtnEn: str(parsed.clientsPageVisitBtnEn),

      foundersPageTagAr: str(parsed.foundersPageTagAr),
      foundersPageTagEn: str(parsed.foundersPageTagEn),
      foundersPageTitleAr: str(parsed.foundersPageTitleAr),
      foundersPageTitleEn: str(parsed.foundersPageTitleEn),
      foundersPageSubtitleAr: str(parsed.foundersPageSubtitleAr),
      foundersPageSubtitleEn: str(parsed.foundersPageSubtitleEn),
      foundersPageEmptyTitleAr: str(parsed.foundersPageEmptyTitleAr),
      foundersPageEmptyTitleEn: str(parsed.foundersPageEmptyTitleEn),
      foundersPageEmptyDescAr: str(parsed.foundersPageEmptyDescAr),
      foundersPageEmptyDescEn: str(parsed.foundersPageEmptyDescEn),
      foundersPageEducationLabelAr: str(parsed.foundersPageEducationLabelAr),
      foundersPageEducationLabelEn: str(parsed.foundersPageEducationLabelEn),
      foundersPagePortfolioBtnAr: str(parsed.foundersPagePortfolioBtnAr),
      foundersPagePortfolioBtnEn: str(parsed.foundersPagePortfolioBtnEn),

      contactPageTagAr: str(parsed.contactPageTagAr),
      contactPageTagEn: str(parsed.contactPageTagEn),
      contactPageTitleAr: str(parsed.contactPageTitleAr),
      contactPageTitleEn: str(parsed.contactPageTitleEn),
      contactPageSubtitleAr: str(parsed.contactPageSubtitleAr),
      contactPageSubtitleEn: str(parsed.contactPageSubtitleEn),
      contactPageChannelsTitleAr: str(parsed.contactPageChannelsTitleAr),
      contactPageChannelsTitleEn: str(parsed.contactPageChannelsTitleEn),
      contactPageChannelsDescAr: str(parsed.contactPageChannelsDescAr),
      contactPageChannelsDescEn: str(parsed.contactPageChannelsDescEn),
      contactPageConsultBadgeAr: str(parsed.contactPageConsultBadgeAr),
      contactPageConsultBadgeEn: str(parsed.contactPageConsultBadgeEn),
      contactPageConsultTitleAr: str(parsed.contactPageConsultTitleAr),
      contactPageConsultTitleEn: str(parsed.contactPageConsultTitleEn),
      contactPageConsultDescAr: str(parsed.contactPageConsultDescAr),
      contactPageConsultDescEn: str(parsed.contactPageConsultDescEn),
      contactPageBuilderBadgeAr: str(parsed.contactPageBuilderBadgeAr),
      contactPageBuilderBadgeEn: str(parsed.contactPageBuilderBadgeEn),
      contactPageBuilderTitleAr: str(parsed.contactPageBuilderTitleAr),
      contactPageBuilderTitleEn: str(parsed.contactPageBuilderTitleEn),
      contactPageBuilderDescAr: str(parsed.contactPageBuilderDescAr),
      contactPageBuilderDescEn: str(parsed.contactPageBuilderDescEn),
      contactPageBuilderBtnAr: str(parsed.contactPageBuilderBtnAr),
      contactPageBuilderBtnEn: str(parsed.contactPageBuilderBtnEn),
      contactPageFormTitleAr: str(parsed.contactPageFormTitleAr),
      contactPageFormTitleEn: str(parsed.contactPageFormTitleEn),
      contactPageFormDescAr: str(parsed.contactPageFormDescAr),
      contactPageFormDescEn: str(parsed.contactPageFormDescEn),
      contactPageFormBtnAr: str(parsed.contactPageFormBtnAr),
      contactPageFormBtnEn: str(parsed.contactPageFormBtnEn)
    };
  } catch {
    return base;
  }
}
