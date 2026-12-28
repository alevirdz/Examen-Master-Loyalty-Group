import { Injectable } from '@angular/core';
import { ApiClientService } from '../core/http/api-client.service';
import { PurchasedArticle } from './purchased-article';

export interface PurchaseItemRequest {
  articleId: string;
  quantity: number;
}

@Injectable({ providedIn: 'root' })
export class PurchasesApiService {
  constructor(private apiClient: ApiClientService) {}

  getMyPurchases(): Promise<PurchasedArticle[]> {
    return this.apiClient.get<PurchasedArticle[]>('/purchases');
  }

  purchaseArticles(items: PurchaseItemRequest[]): Promise<void> {
    return this.apiClient.post<void>('/purchases', { items });
  }
}
