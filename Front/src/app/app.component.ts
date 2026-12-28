import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CartService } from './cart/cart.service';
import { SessionService } from './core/authentication/session.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html'
})
export class AppComponent {
  constructor(
    public sessionService: SessionService,
    public cartService: CartService,
    private router: Router
  ) {}

  logout(): void {
    this.sessionService.endSession();
    this.cartService.clearCart();
    this.router.navigate(['/']);
  }
}
