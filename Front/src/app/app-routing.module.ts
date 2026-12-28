import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ArticlesPageComponent } from './articles/articles-page.component';
import { LoginPageComponent } from './authentication/login-page.component';
import { RegisterPageComponent } from './authentication/register-page.component';
import { CartPageComponent } from './cart/cart-page.component';
import { CatalogPageComponent } from './catalog/catalog-page.component';
import { RoleGuard } from './core/authentication/role.guard';
import { CustomersPageComponent } from './customers/customers-page.component';
import { PurchasesPageComponent } from './purchases/purchases-page.component';
import { StoresPageComponent } from './stores/stores-page.component';

const customerOnly = { canActivate: [RoleGuard], data: { role: 'Customer' } };
const administratorOnly = { canActivate: [RoleGuard], data: { role: 'Administrator' } };

const routes: Routes = [
  { path: '', component: CatalogPageComponent },
  { path: 'login', component: LoginPageComponent },
  { path: 'register', component: RegisterPageComponent },
  { path: 'cart', component: CartPageComponent },
  { path: 'purchases', component: PurchasesPageComponent, ...customerOnly },
  { path: 'admin/stores', component: StoresPageComponent, ...administratorOnly },
  { path: 'admin/articles', component: ArticlesPageComponent, ...administratorOnly },
  { path: 'admin/customers', component: CustomersPageComponent, ...administratorOnly },
  { path: '**', redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
