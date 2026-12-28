import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { CrudPageDirective } from '../core/crud-page.directive';
import { Store, StoreRequest } from './store';
import { StoresApiService } from './stores-api.service';

@Component({
  selector: 'app-stores-page',
  templateUrl: './stores-page.component.html'
})
export class StoresPageComponent extends CrudPageDirective<StoreRequest, StoreRequest, Store> {
  readonly form = this.formBuilder.group({
    branchName: ['', [Validators.required, Validators.maxLength(150)]],
    address: ['', [Validators.required, Validators.maxLength(300)]]
  });

  constructor(private formBuilder: FormBuilder, storesApi: StoresApiService) {
    super(storesApi);
  }

  protected fillForm(store: Store): void {
    this.form.patchValue(store);
  }

  protected resetForm(): void {
    this.form.reset({ branchName: '', address: '' });
  }
}
