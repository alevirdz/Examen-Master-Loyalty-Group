import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthenticationService } from '../core/authentication/authentication.service';
import { SessionService } from '../core/authentication/session.service';
import { getErrorMessage } from '../core/http/get-error-message';

@Component({
  selector: 'app-login-page',
  templateUrl: './login-page.component.html'
})
export class LoginPageComponent {
  errorMessage = '';
  isSending = false;

  readonly form = this.formBuilder.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });

  constructor(
    private formBuilder: FormBuilder,
    private authenticationService: AuthenticationService,
    private sessionService: SessionService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  async login(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.errorMessage = '';
    this.isSending = true;

    try {
      await this.authenticationService.login(this.form.value);
      this.router.navigateByUrl(this.getDestinationUrl());
    } catch (error) {
      this.errorMessage = getErrorMessage(error);
    }

    this.isSending = false;
  }

  private getDestinationUrl(): string {
    const defaultUrl = this.sessionService.isAdministrator ? '/admin/articles' : '/';

    return this.route.snapshot.queryParamMap.get('returnUrl') ?? defaultUrl;
  }
}
