import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';

interface UserProfile {
  firstName: string;
  lastName: string;
  email: string;
  username: string;
}

@Component({
  imports: [],
  selector: 'app-payroll',
  styleUrl: './payroll.css',
  templateUrl: './payroll.html',
})
export class Payroll {
  private readonly http = inject(HttpClient);

  readonly user = signal<UserProfile | null>(null);
  readonly errorMessage = signal('');

  getProfile(): void {
    this.errorMessage.set('');

    this.http.get<UserProfile>('https://dummyjson.com/auth/me').subscribe({
      next: (user) => this.user.set(user),
      error: () => {
        this.user.set(null);
        this.errorMessage.set('Could not load your profile. Please try again.');
      },
    });
  }
}
