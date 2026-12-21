import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { Auth } from './auth';
export const authGuard = () => {
    const auth = inject(Auth);
    const router = inject(Router);
    return auth.isLoggedIn() ? true : router.createUrlTree(['/login']);
};
