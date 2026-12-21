import { __decorate } from "tslib";
import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
let Payroll = class Payroll {
    http = inject(HttpClient);
    user = signal(null);
    errorMessage = signal('');
    getProfile() {
        this.errorMessage.set('');
        this.http.get('https://dummyjson.com/auth/me').subscribe({
            next: (user) => this.user.set(user),
            error: () => {
                this.user.set(null);
                this.errorMessage.set('Could not load your profile. Please try again.');
            },
        });
    }
};
Payroll = __decorate([
    Component({
        imports: [],
        selector: 'app-payroll',
        styleUrl: './payroll.css',
        templateUrl: './payroll.html',
    })
], Payroll);
export { Payroll };
