import { Routes } from '@angular/router';
import { authGuard, LoginComponent, RegisterComponent, ForgotPasswordComponent } from '@frontend/shared/core';
import { WarehouseLayoutComponent } from './layout/warehouse-layout.component';

export const appRoutes: Routes = [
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
    {
        path: '',
        component: WarehouseLayoutComponent,
        canActivate: [authGuard],
        children: [
            {
                path: '',
                redirectTo: 'warehouses',
                pathMatch: 'full'
            },
            // Warehouses
            {
                path: 'warehouses',
                loadComponent: () => import('./features/warehouse/warehouses/list/list.component').then(m => m.WarehousesListComponent)
            },
            // Products
            {
                path: 'products',
                loadComponent: () => import('./features/warehouse/products/list/list.component').then(m => m.ProductsListComponent)
            },
            // Categories
            {
                path: 'categories',
                loadComponent: () => import('./features/warehouse/categories/list/list.component').then(m => m.CategoriesListComponent)
            },
            // Inventory
            {
                path: 'inventory',
                loadComponent: () => import('./features/warehouse/inventory/overview/overview.component').then(m => m.InventoryOverviewComponent)
            },
            {
                path: 'inventory/stock-in',
                loadComponent: () => import('./features/warehouse/inventory/stock-in/stock-in.component').then(m => m.StockInComponent)
            },
            {
                path: 'inventory/stock-out',
                loadComponent: () => import('./features/warehouse/inventory/stock-out/stock-out.component').then(m => m.StockOutComponent)
            },
            {
                path: 'inventory/transfer',
                loadComponent: () => import('./features/warehouse/inventory/transfer/transfer.component').then(m => m.StockTransferComponent)
            }
        ]
    },
    {
        path: '**',
        redirectTo: ''
    }
];
