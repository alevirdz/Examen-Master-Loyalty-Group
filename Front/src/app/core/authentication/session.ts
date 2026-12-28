export type CustomerRole = 'Customer' | 'Administrator';

export interface Session {
  token: string;
  expiresAt: string;
  customerId: string;
  firstName: string;
  role: CustomerRole;
}
