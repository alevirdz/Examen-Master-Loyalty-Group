import { Injectable } from '@angular/core';
import { ApiClientService } from '../core/http/api-client.service';
import { CrudApiService } from '../core/http/crud-api.service';
import { Store, StoreRequest } from './store';

@Injectable({ providedIn: 'root' })
export class StoresApiService extends CrudApiService<StoreRequest, StoreRequest, Store> {
  constructor(apiClient: ApiClientService) {
    super(apiClient, '/stores');
  }
}
