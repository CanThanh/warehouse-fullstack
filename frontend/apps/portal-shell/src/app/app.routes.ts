import { Routes } from '@angular/router';
import { authGuard, LoginComponent, RegisterComponent, ForgotPasswordComponent } from '@frontend/shared/core';

export const appRoutes: Routes = [
    // Auth routes (shared)
    {
        path: 'login',
        component: LoginComponent
    },
    {
        path: 'register',
        component: RegisterComponent
    },
    {
        path: 'forgot-password',
        component: ForgotPasswordComponent
    },

    // Admin Portal routes
    {
        path: 'admin',
        canActivate: [authGuard],
        loadChildren: () => import('./routes/admin.routes').then(m => m.adminRoutes)
    },

    // Warehouse Portal routes
    {
        path: 'warehouse',
        canActivate: [authGuard],
        loadChildren: () => import('./routes/warehouse.routes').then(m => m.warehouseRoutes)
    },

    // Default redirect to admin
    {
        path: '',
        redirectTo: 'admin',
        pathMatch: 'full'
    },

    // Wildcard redirect
    {
        path: '**',
        redirectTo: 'admin'
    }
];
