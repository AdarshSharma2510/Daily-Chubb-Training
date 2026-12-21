import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../auth';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-login',
  templateUrl: './login.html',
})
export class Login {
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);

  username = '';
  password = '';
  readonly errorMessage = signal('');

  login(): void {
    this.errorMessage.set('');

    this.auth.login(this.username, this.password).subscribe({
      next: () => {
        void this.router.navigate(['/payroll']);
      },
      error: () => {
        this.errorMessage.set('Sign-in failed. Check your username and password, then try again.');
      },
    });
  }
}
