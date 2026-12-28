import { Injectable } from '@angular/core';
import { CustomerRole, Session } from './session';

const SESSION_KEY = 'session';

@Injectable({ providedIn: 'root' })
export class SessionService {
  private session: Session | null = this.readStoredSession();

  get token(): string | null {
    return this.session?.token ?? null;
  }

  get firstName(): string {
    return this.session?.firstName ?? '';
  }

  get isAuthenticated(): boolean {
    return this.session !== null;
  }

  get isAdministrator(): boolean {
    return this.hasRole('Administrator');
  }

  hasRole(role: CustomerRole): boolean {
    return this.session?.role === role;
  }

  startSession(session: Session): void {
    this.session = session;
    sessionStorage.setItem(SESSION_KEY, JSON.stringify(session));
  }

  endSession(): void {
    this.session = null;
    sessionStorage.removeItem(SESSION_KEY);
  }

  private readStoredSession(): Session | null {
    const storedSession = sessionStorage.getItem(SESSION_KEY);

    return storedSession ? JSON.parse(storedSession) : null;
  }
}
