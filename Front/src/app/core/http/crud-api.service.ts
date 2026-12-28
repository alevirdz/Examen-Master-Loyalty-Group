import { ApiClientService } from './api-client.service';

export abstract class CrudApiService<TCreateRequest, TUpdateRequest, TResponse> {
  protected constructor(protected apiClient: ApiClientService, protected resourcePath: string) {}

  getAll(): Promise<TResponse[]> {
    return this.apiClient.get<TResponse[]>(this.resourcePath);
  }

  create(request: TCreateRequest): Promise<TResponse> {
    return this.apiClient.post<TResponse>(this.resourcePath, request);
  }

  update(id: string, request: TUpdateRequest): Promise<TResponse> {
    return this.apiClient.put<TResponse>(`${this.resourcePath}/${id}`, request);
  }

  delete(id: string): Promise<void> {
    return this.apiClient.delete(`${this.resourcePath}/${id}`);
  }
}
