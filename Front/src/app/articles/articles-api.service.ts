import { Injectable } from '@angular/core';
import { ApiClientService } from '../core/http/api-client.service';
import { CrudApiService } from '../core/http/crud-api.service';
import { Article, ArticleRequest } from './article';

@Injectable({ providedIn: 'root' })
export class ArticlesApiService extends CrudApiService<ArticleRequest, ArticleRequest, Article> {
  constructor(apiClient: ApiClientService) {
    super(apiClient, '/articles');
  }

  changeImage(id: string, image: File): Promise<Article> {
    const formData = new FormData();
    formData.append('image', image);

    return this.apiClient.put<Article>(`${this.resourcePath}/${id}/image`, formData);
  }
}
