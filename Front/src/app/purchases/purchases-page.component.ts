import { Component, OnInit } from '@angular/core';
import { getErrorMessage } from '../core/http/get-error-message';
import { PurchasedArticle } from './purchased-article';
import { PurchasesApiService } from './purchases-api.service';

@Component({
  selector: 'app-purchases-page',
  templateUrl: './purchases-page.component.html'
})
export class PurchasesPageComponent implements OnInit {
  purchasedArticles: PurchasedArticle[] = [];
  errorMessage = '';
  isLoading = true;

  constructor(private purchasesApi: PurchasesApiService) {}

  async ngOnInit(): Promise<void> {
    try {
      this.purchasedArticles = await this.purchasesApi.getMyPurchases();
    } catch (error) {
      this.errorMessage = getErrorMessage(error);
    }

    this.isLoading = false;
  }
}
