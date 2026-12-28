import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import axios, { AxiosError, AxiosInstance } from 'axios';
import { SessionService } from '../authentication/session.service';

@Injectable({ providedIn: 'root' })
export class ApiClientService {
  private readonly axiosInstance: AxiosInstance = axios.create({ baseURL: '/api' });

  constructor(private sessionService: SessionService, private router: Router) {
    this.sendTokenInEveryRequest();
    this.redirectToLoginWhenSessionExpires();
  }

  async get<TResponse>(path: string): Promise<TResponse> {
    return (await this.axiosInstance.get<TResponse>(path)).data;
  }

  async post<TResponse>(path: string, body: unknown): Promise<TResponse> {
    return (await this.axiosInstance.post<TResponse>(path, body)).data;
  }

  async put<TResponse>(path: string, body: unknown): Promise<TResponse> {
    return (await this.axiosInstance.put<TResponse>(path, body)).data;
  }

  async delete(path: string): Promise<void> {
    await this.axiosInstance.delete(path);
  }

  private sendTokenInEveryRequest(): void {
    this.axiosInstance.interceptors.request.use(request => {
      if (this.sessionService.token) {
        request.headers.set('Authorization', `Bearer ${this.sessionService.token}`);
      }

      return request;
    });
  }

  private redirectToLoginWhenSessionExpires(): void {
    this.axiosInstance.interceptors.response.use(
      response => response,
      (error: AxiosError) => {
        if (error.response?.status === 401 && this.sessionService.isAuthenticated) {
          this.sessionService.endSession();
          this.router.navigate(['/login'], { queryParams: { returnUrl: this.router.url } });
        }

        return Promise.reject(error);
      }
    );
  }
}
