export interface CreateContactMessageRequest {
  fullName: string;
  email: string;
  phone?: string | null;
  subject: string;
  message: string;
}

export interface ContactMessageResponse {
  id: string;
  fullName: string;
  email: string;
  phone?: string | null;
  subject: string;
  message: string;
  status: string;
  createdAtUtc: string;
}
