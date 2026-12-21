import { __decorate } from "tslib";
import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
let Reports = class Reports {
    reports = inject(ActivatedRoute).snapshot.data['reportData'];
};
Reports = __decorate([
    Component({
        imports: [RouterLink],
        selector: 'app-reports',
        templateUrl: './reports.html',
    })
], Reports);
export { Reports };
