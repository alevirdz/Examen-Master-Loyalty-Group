import { Injectable } from '@angular/core';
import { Article } from '../articles/article';
import { CartItem } from './cart-item';

const CART_KEY = 'cart';

@Injectable({ providedIn: 'root' })
export class CartService {
  private cartItems: CartItem[] = this.readStoredItems();

  get items(): CartItem[] {
    return this.cartItems;
  }

  get articleCount(): number {
    return this.cartItems.reduce((count, item) => count + item.quantity, 0);
  }

  get total(): number {
    return this.cartItems.reduce((total, item) => total + item.quantity * item.unitPrice, 0);
  }

  getQuantity(articleId: string): number {
    return this.cartItems.find(item => item.articleId === articleId)?.quantity ?? 0;
  }

  addArticle(article: Article): void {
    const quantity = this.getQuantity(article.id) + 1;

    if (quantity > article.stock) {
      return;
    }

    if (quantity === 1) {
      this.saveItems([...this.cartItems, this.createItem(article, quantity)]);
    } else {
      this.changeQuantity(article.id, quantity);
    }
  }

  changeQuantity(articleId: string, quantity: number): void {
    this.saveItems(this.cartItems.map(item => (item.articleId === articleId ? { ...item, quantity } : item)));
  }

  removeArticle(articleId: string): void {
    this.saveItems(this.cartItems.filter(item => item.articleId !== articleId));
  }

  updateFromCatalog(articles: Article[]): void {
    const availableArticles = articles.filter(article => article.stock > 0 && this.getQuantity(article.id) > 0);

    this.saveItems(
      availableArticles.map(article =>
        this.createItem(article, Math.min(this.getQuantity(article.id), article.stock))
      )
    );
  }

  clearCart(): void {
    this.saveItems([]);
  }

  private createItem(article: Article, quantity: number): CartItem {
    return {
      articleId: article.id,
      description: article.description,
      imagePath: article.imagePath,
      unitPrice: article.price,
      stock: article.stock,
      quantity
    };
  }

  private saveItems(items: CartItem[]): void {
    this.cartItems = items;
    localStorage.setItem(CART_KEY, JSON.stringify(items));
  }

  private readStoredItems(): CartItem[] {
    return JSON.parse(localStorage.getItem(CART_KEY) ?? '[]');
  }
}
