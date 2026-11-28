export interface CreateProjectRequest {
  projectType: string;
  projectScope: string;
  complexity: string;
  projectDescription: string;
  selectedFeatures: string[];
  fullName: string;
  companyName?: string | null;
  email: string;
  phone: string;
}

export interface ProjectRequestResponse {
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
  status: string;
  createdAtUtc: string;
}
