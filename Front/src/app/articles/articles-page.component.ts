import { Component, ElementRef, ViewChild } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { CrudPageDirective } from '../core/crud-page.directive';
import { Store } from '../stores/store';
import { StoresApiService } from '../stores/stores-api.service';
import { Article, ArticleRequest } from './article';
import { ArticlesApiService } from './articles-api.service';
import { getStoreNames } from './get-store-names';

@Component({
  selector: 'app-articles-page',
  templateUrl: './articles-page.component.html'
})
export class ArticlesPageComponent extends CrudPageDirective<ArticleRequest, ArticleRequest, Article> {
  @ViewChild('imageInput') imageInput!: ElementRef<HTMLInputElement>;

  stores: Store[] = [];

  readonly form = this.formBuilder.group({
    code: ['', [Validators.required, Validators.maxLength(50)]],
    description: ['', [Validators.required, Validators.maxLength(500)]],
    price: [null, [Validators.required, Validators.min(0.01)]],
    stock: [0, [Validators.required, Validators.min(0), Validators.pattern(/^\d+$/)]],
    storeIds: [[]]
  });

  constructor(
    private formBuilder: FormBuilder,
    private articlesApi: ArticlesApiService,
    private storesApi: StoresApiService
  ) {
    super(articlesApi);
  }

  getStoreNames(article: Article): string {
    return getStoreNames(article, this.stores);
  }

  isStoreSelected(storeId: string): boolean {
    return this.form.value.storeIds.includes(storeId);
  }

  toggleStore(storeId: string): void {
    const selectedStoreIds: string[] = this.form.value.storeIds;
    const storeIds = this.isStoreSelected(storeId)
      ? selectedStoreIds.filter(selectedStoreId => selectedStoreId !== storeId)
      : [...selectedStoreIds, storeId];

    this.form.patchValue({ storeIds });
  }

  protected async loadRecords(): Promise<void> {
    this.stores = await this.storesApi.getAll();
    await super.loadRecords();
  }

  protected async completeSave(article: Article): Promise<void> {
    const image = this.imageInput.nativeElement.files?.[0];

    if (image) {
      await this.articlesApi.changeImage(article.id, image);
    }
  }

  protected fillForm(article: Article): void {
    this.form.patchValue({ ...article, storeIds: article.stores.map(articleStore => articleStore.storeId) });
    this.clearSelectedImage();
  }

  protected resetForm(): void {
    this.form.reset({ code: '', description: '', price: null, stock: 0, storeIds: [] });
    this.clearSelectedImage();
  }

  private clearSelectedImage(): void {
    this.imageInput.nativeElement.value = '';
  }
}
