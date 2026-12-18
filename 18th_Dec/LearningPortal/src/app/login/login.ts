import { Component, inject, signal } from '@angular/core';
import { AuthGuard } from '../auth-guard';
import { Router } from '@angular/router';

@Component({
  imports: [],
  selector: 'app-login',
  templateUrl: './login.html',
})
export class Login {

  authGuard = inject(AuthGuard);
  router = inject(Router);

  errorMessage = signal('');

  login(username: string, password: string) {

    if (this.authGuard.login(username, password)) {
      this.errorMessage.set('');
      this.router.navigate(['/dashboard']);
    }
    else {
      this.errorMessage.set('Invalid username or password');
    }
  }
}