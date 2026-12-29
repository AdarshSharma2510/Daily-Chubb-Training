import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { Employees } from './components/employees/employees';
import { Contact } from './components/contact/contact';
import { NotFound } from './components/not-found/not-found';

export const routes: Routes = [

    {
        path: '',
        redirectTo: 'home',
        pathMatch: 'full'
    },

    {
        path: 'home',
        component: Home
    },

    {
        path: 'employees',
        component: Employees
    },

    {
        path: 'contact',
        component: Contact
    },

    // 404 route
    {
        path: '**',
        component: NotFound
    }

];