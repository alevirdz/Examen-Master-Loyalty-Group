import { Injectable } from '@angular/core';
import { CreateCustomerRequest } from '../../customers/customer';
import { ApiClientService } from '../http/api-client.service';
import { Session } from './session';
import { SessionService } from './session.service';

export interface LoginRequest {
  email: string;
  password: string;
}

@Injectable({ providedIn: 'root' })
export class AuthenticationService {
  constructor(private apiClient: ApiClientService, private sessionService: SessionService) {}

  async login(request: LoginRequest): Promise<void> {
    this.sessionService.startSession(await this.apiClient.post<Session>('/authentication/login', request));
  }

  async register(request: CreateCustomerRequest): Promise<void> {
    this.sessionService.startSession(await this.apiClient.post<Session>('/authentication/register', request));
  }
}
