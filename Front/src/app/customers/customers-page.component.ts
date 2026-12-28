import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { CrudPageDirective } from '../core/crud-page.directive';
import { PurchasedArticle } from '../purchases/purchased-article';
import { CreateCustomerRequest, Customer, UpdateCustomerRequest } from './customer';
import { CustomersApiService } from './customers-api.service';

@Component({
  selector: 'app-customers-page',
  templateUrl: './customers-page.component.html'
})
export class CustomersPageComponent
  extends CrudPageDirective<CreateCustomerRequest, UpdateCustomerRequest, Customer> {
  selectedCustomer: Customer | null = null;
  purchasedArticles: PurchasedArticle[] = [];

  readonly form = this.formBuilder.group({
    firstName: ['', [Validators.required, Validators.maxLength(100)]],
    lastName: ['', [Validators.required, Validators.maxLength(150)]],
    address: ['', [Validators.required, Validators.maxLength(300)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    password: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(100)]]
  });

  constructor(private formBuilder: FormBuilder, private customersApi: CustomersApiService) {
    super(customersApi);
  }

  async showPurchasedArticles(customer: Customer): Promise<void> {
    await this.runAndShowErrors(async () => {
      this.purchasedArticles = await this.customersApi.getPurchasedArticles(customer.id);
      this.selectedCustomer = customer;
    });
  }

  protected fillForm(customer: Customer): void {
    this.form.patchValue(customer);
    this.form.get('password')?.disable();
  }

  protected resetForm(): void {
    this.form.get('password')?.enable();
    this.form.reset({ firstName: '', lastName: '', address: '', email: '', password: '' });
  }
}
