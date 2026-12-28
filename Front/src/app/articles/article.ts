export interface ArticleStore {
  storeId: string;
  assignedAt: string;
}

export interface Article {
  id: string;
  code: string;
  description: string;
  price: number;
  stock: number;
  imagePath: string | null;
  stores: ArticleStore[];
}

export interface ArticleRequest {
  code: string;
  description: string;
  price: number;
  stock: number;
  storeIds: string[];
}
