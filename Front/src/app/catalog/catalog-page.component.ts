import { Component, OnInit } from '@angular/core';
import { Article } from '../articles/article';
import { ArticlesApiService } from '../articles/articles-api.service';
import { getStoreNames } from '../articles/get-store-names';
import { CartService } from '../cart/cart.service';
import { SessionService } from '../core/authentication/session.service';
import { getErrorMessage } from '../core/http/get-error-message';
import { Store } from '../stores/store';
import { StoresApiService } from '../stores/stores-api.service';

@Component({
  selector: 'app-catalog-page',
  templateUrl: './catalog-page.component.html'
})
export class CatalogPageComponent implements OnInit {
  articles: Article[] = [];
  errorMessage = '';
  isLoading = true;

  private stores: Store[] = [];

  constructor(
    public cartService: CartService,
    public sessionService: SessionService,
    private articlesApi: ArticlesApiService,
    private storesApi: StoresApiService
  ) {}

  async ngOnInit(): Promise<void> {
    try {
      [this.articles, this.stores] = await Promise.all([this.articlesApi.getAll(), this.storesApi.getAll()]);
    } catch (error) {
      this.errorMessage = getErrorMessage(error);
    }

    this.isLoading = false;
  }

  getStoreNames(article: Article): string {
    return getStoreNames(article, this.stores);
  }

  canAddToCart(article: Article): boolean {
    return this.cartService.getQuantity(article.id) < article.stock;
  }
}
