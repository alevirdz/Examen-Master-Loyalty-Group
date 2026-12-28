export interface CartItem {
  articleId: string;
  description: string;
  imagePath: string | null;
  unitPrice: number;
  stock: number;
  quantity: number;
}
