import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ArticlesApiService } from '../articles/articles-api.service';
import { SessionService } from '../core/authentication/session.service';
import { getErrorMessage } from '../core/http/get-error-message';
import { PurchasesApiService } from '../purchases/purchases-api.service';
import { CartService } from './cart.service';

@Component({
  selector: 'app-cart-page',
  templateUrl: './cart-page.component.html'
})
export class CartPageComponent implements OnInit {
  errorMessage = '';
  isPurchasing = false;

  constructor(
    public cartService: CartService,
    private articlesApi: ArticlesApiService,
    private purchasesApi: PurchasesApiService,
    private sessionService: SessionService,
    private router: Router
  ) {}

  async ngOnInit(): Promise<void> {
    try {
      await this.updateCart();
    } catch (error) {
      this.errorMessage = getErrorMessage(error);
    }
  }

  async purchaseCart(): Promise<void> {
    if (!this.sessionService.isAuthenticated) {
      this.router.navigate(['/login'], { queryParams: { returnUrl: '/cart' } });
      return;
    }

    this.isPurchasing = true;

    try {
      await this.purchasesApi.purchaseArticles(
        this.cartService.items.map(({ articleId, quantity }) => ({ articleId, quantity }))
      );
      this.cartService.clearCart();
      this.router.navigate(['/purchases']);
    } catch (error) {
      this.errorMessage = getErrorMessage(error);
    }

    this.isPurchasing = false;
  }

  private async updateCart(): Promise<void> {
    this.cartService.updateFromCatalog(await this.articlesApi.getAll());
  }
}
