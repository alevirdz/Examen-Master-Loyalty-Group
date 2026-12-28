import { Component, Input } from '@angular/core';
import { PurchasedArticle } from './purchased-article';

@Component({
  selector: 'app-purchased-articles-table',
  templateUrl: './purchased-articles-table.component.html'
})
export class PurchasedArticlesTableComponent {
  @Input() purchasedArticles: PurchasedArticle[] = [];
}
