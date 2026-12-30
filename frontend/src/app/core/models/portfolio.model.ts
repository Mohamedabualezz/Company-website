export interface PortfolioProject {
  id: string;
  title: string;
  slug: string;
  shortDescription: string;
  description: string;
  category: 'Web' | 'Mobile' | 'AI' | 'SaaS' | 'ERP' | string;
  technologies: string[];
  thumbnailUrl: string;
  galleryImages?: string[];
  projectUrl?: string | null;
  isFeatured: boolean;
  displayOrder: number;
  createdAtUtc: string;
}
