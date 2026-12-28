import { registerLocaleData } from '@angular/common';
import mexicanSpanish from '@angular/common/locales/es-MX';
import { DEFAULT_CURRENCY_CODE, LOCALE_ID, NgModule } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { ArticlesPageComponent } from './articles/articles-page.component';
import { LoginPageComponent } from './authentication/login-page.component';
import { RegisterPageComponent } from './authentication/register-page.component';
import { CartPageComponent } from './cart/cart-page.component';
import { CatalogPageComponent } from './catalog/catalog-page.component';
import { CustomersPageComponent } from './customers/customers-page.component';
import { PurchasedArticlesTableComponent } from './purchases/purchased-articles-table.component';
import { PurchasesPageComponent } from './purchases/purchases-page.component';
import { StoresPageComponent } from './stores/stores-page.component';

registerLocaleData(mexicanSpanish);

@NgModule({
  declarations: [
    AppComponent,
    ArticlesPageComponent,
    CartPageComponent,
    CatalogPageComponent,
    CustomersPageComponent,
    LoginPageComponent,
    PurchasedArticlesTableComponent,
    PurchasesPageComponent,
    RegisterPageComponent,
    StoresPageComponent
  ],
  imports: [BrowserModule, ReactiveFormsModule, AppRoutingModule],
  providers: [
    { provide: LOCALE_ID, useValue: 'es-MX' },
    { provide: DEFAULT_CURRENCY_CODE, useValue: 'MXN' }
  ],
  bootstrap: [AppComponent]
})
export class AppModule {}
