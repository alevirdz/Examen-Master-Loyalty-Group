import { Injectable } from '@angular/core';
import { ApiClientService } from '../core/http/api-client.service';
import { CrudApiService } from '../core/http/crud-api.service';
import { PurchasedArticle } from '../purchases/purchased-article';
import { CreateCustomerRequest, Customer, UpdateCustomerRequest } from './customer';

@Injectable({ providedIn: 'root' })
export class CustomersApiService extends CrudApiService<CreateCustomerRequest, UpdateCustomerRequest, Customer> {
  constructor(apiClient: ApiClientService) {
    super(apiClient, '/customers');
  }

  getPurchasedArticles(id: string): Promise<PurchasedArticle[]> {
    return this.apiClient.get<PurchasedArticle[]>(`${this.resourcePath}/${id}/articles`);
  }
}
