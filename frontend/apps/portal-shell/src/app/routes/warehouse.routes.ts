import { Routes } from '@angular/router';
import { WarehouseLayoutComponent } from '../layout/warehouse-layout.component';

export const warehouseRoutes: Routes = [
    {
        path: '',
        component: WarehouseLayoutComponent,
        children: [
            {
                path: '',
                redirectTo: 'warehouses',
                pathMatch: 'full'
            },
            // Warehouses
            {
                path: 'warehouses',
                loadComponent: () => import('../../../../warehouse-portal/src/app/features/warehouse/warehouses/list/list.component').then(m => m.WarehousesListComponent)
            },
            // Products
            {
                path: 'products',
                loadComponent: () => import('../../../../warehouse-portal/src/app/features/warehouse/products/list/list.component').then(m => m.ProductsListComponent)
            },
            // Categories
            {
                path: 'categories',
                loadComponent: () => import('../../../../warehouse-portal/src/app/features/warehouse/categories/list/list.component').then(m => m.CategoriesListComponent)
            },
            // Inventory
            {
                path: 'inventory',
                loadComponent: () => import('../../../../warehouse-portal/src/app/features/warehouse/inventory/overview/overview.component').then(m => m.InventoryOverviewComponent)
            },
            {
                path: 'inventory/stock-in',
                loadComponent: () => import('../../../../warehouse-portal/src/app/features/warehouse/inventory/stock-in/stock-in.component').then(m => m.StockInComponent)
            },
            {
                path: 'inventory/stock-out',
                loadComponent: () => import('../../../../warehouse-portal/src/app/features/warehouse/inventory/stock-out/stock-out.component').then(m => m.StockOutComponent)
            },
            {
                path: 'inventory/transfer',
                loadComponent: () => import('../../../../warehouse-portal/src/app/features/warehouse/inventory/transfer/transfer.component').then(m => m.StockTransferComponent)
            }
        ]
    }
];
