import { Routes } from '@angular/router';
import { authGuard, LoginComponent, RegisterComponent, ForgotPasswordComponent } from '@frontend/shared/core';
import { AdminLayoutComponent } from './layout/admin-layout.component';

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
        component: AdminLayoutComponent,
        canActivate: [authGuard],
        children: [
            {
                path: '',
                redirectTo: 'dashboard',
                pathMatch: 'full'
            },
            {
                path: 'dashboard',
                loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)
            },
            {
                path: 'users',
                loadComponent: () => import('./features/users/list/list.component').then(m => m.UsersListComponent)
            },
            {
                path: 'roles',
                loadComponent: () => import('./features/roles/list/list.component').then(m => m.RolesListComponent)
            },
            {
                path: 'groups',
                loadComponent: () => import('./features/groups/list/list.component').then(m => m.GroupsListComponent)
            },
            {
                path: 'menus',
                loadComponent: () => import('./features/menus/list/list.component').then(m => m.MenusListComponent)
            },
            // Junction tables
            {
                path: 'group-roles',
                loadComponent: () => import('./features/group-roles/group-roles.component').then(m => m.GroupRolesComponent)
            },
            {
                path: 'role-permissions',
                loadComponent: () => import('./features/role-permissions/role-permissions.component').then(m => m.RolePermissionsComponent)
            },
            {
                path: 'user-groups',
                loadComponent: () => import('./features/user-groups/user-groups.component').then(m => m.UserGroupsComponent)
            },
            {
                path: 'user-roles',
                loadComponent: () => import('./features/user-roles/user-roles.component').then(m => m.UserRolesComponent)
            },
            // Asset Management
            // {
            //     path: 'asset-categories',
            //     loadComponent: () => import('./features/asset-categories/list/list.component').then(m => m.AssetCategoriesListComponent)
            // },
            // {
            //     path: 'departments',
            //     loadComponent: () => import('./features/departments/list/list.component').then(m => m.DepartmentsListComponent)
            // },
            // {
            //     path: 'assets',
            //     loadComponent: () => import('./features/assets/list/list.component').then(m => m.AssetsListComponent)
            // },
            // {
            //     path: 'warranty-claims',
            //     loadComponent: () => import('./features/warranty-claims/list/list.component').then(m => m.WarrantyClaimsListComponent)
            // },
            // {
            //     path: 'asset-reports',
            //     loadComponent: () => import('./features/asset-reports/asset-reports.component').then(m => m.AssetReportsComponent)
            // }
        ]
    },
    {
        path: '**',
        redirectTo: ''
    }
];
