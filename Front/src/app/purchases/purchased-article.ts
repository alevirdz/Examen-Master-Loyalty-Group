export interface PurchasedArticle {
  id: string;
  articleId: string;
  articleCode: string;
  articleDescription: string;
  quantity: number;
  unitPrice: number;
  purchasedAt: string;
}
