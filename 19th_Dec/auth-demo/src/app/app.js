import { __decorate } from "tslib";
import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { Auth } from './auth';
let App = class App {
    auth = inject(Auth);
    router = inject(Router);
    logout() {
        this.auth.logout();
        this.router.navigate(['/login']);
    }
};
App = __decorate([
    Component({
        selector: 'app-root',
        imports: [RouterLink, RouterOutlet],
        templateUrl: './app.html',
        styleUrl: './app.css'
    })
], App);
export { App };
