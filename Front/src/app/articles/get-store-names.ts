import { Store } from '../stores/store';
import { Article } from './article';

export function getStoreNames(article: Article, stores: Store[]): string {
  return stores
    .filter(store => article.stores.some(articleStore => articleStore.storeId === store.id))
    .map(store => store.branchName)
    .join(', ');
}
