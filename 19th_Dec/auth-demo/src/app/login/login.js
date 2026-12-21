import { __decorate } from "tslib";
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../auth';
let Login = class Login {
    auth = inject(Auth);
    router = inject(Router);
    username = '';
    password = '';
    errorMessage = signal('');
    login() {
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
};
Login = __decorate([
    Component({
        imports: [FormsModule, RouterLink],
        selector: 'app-login',
        templateUrl: './login.html',
    })
], Login);
export { Login };
