import { __decorate } from "tslib";
import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../auth';
let Home = class Home {
    auth = inject(Auth);
};
Home = __decorate([
    Component({
        imports: [RouterLink],
        selector: 'app-home',
        templateUrl: './home.html',
    })
], Home);
export { Home };
