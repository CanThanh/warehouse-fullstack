import { Routes } from '@angular/router';
import { AdminLayoutComponent } from '../layout/admin-layout.component';

export const adminRoutes: Routes = [
    {
        path: '',
        component: AdminLayoutComponent,
        children: [
            {
                path: '',
                redirectTo: 'dashboard',
                pathMatch: 'full'
            },
            {
                path: 'dashboard',
                loadComponent: () => import('../../../../admin-portal/src/app/features/dashboard/dashboard.component').then(m => m.DashboardComponent)
            },
            {
                path: 'users',
                loadComponent: () => import('../../../../admin-portal/src/app/features/users/list/list.component').then(m => m.UsersListComponent)
            },
            {
                path: 'roles',
                loadComponent: () => import('../../../../admin-portal/src/app/features/roles/list/list.component').then(m => m.RolesListComponent)
            },
            {
                path: 'groups',
                loadComponent: () => import('../../../../admin-portal/src/app/features/groups/list/list.component').then(m => m.GroupsListComponent)
            },
            {
                path: 'menus',
                loadComponent: () => import('../../../../admin-portal/src/app/features/menus/list/list.component').then(m => m.MenusListComponent)
            },
            // Junction tables
            {
                path: 'group-roles',
                loadComponent: () => import('../../../../admin-portal/src/app/features/group-roles/group-roles.component').then(m => m.GroupRolesComponent)
            },
            {
                path: 'role-permissions',
                loadComponent: () => import('../../../../admin-portal/src/app/features/role-permissions/role-permissions.component').then(m => m.RolePermissionsComponent)
            },
            {
                path: 'user-groups',
                loadComponent: () => import('../../../../admin-portal/src/app/features/user-groups/user-groups.component').then(m => m.UserGroupsComponent)
            },
            {
                path: 'user-roles',
                loadComponent: () => import('../../../../admin-portal/src/app/features/user-roles/user-roles.component').then(m => m.UserRolesComponent)
            },
            // Asset Management
            {
                path: 'asset-categories',
                loadComponent: () => import('../../../../admin-portal/src/app/features/asset-categories/list/list.component').then(m => m.AssetCategoriesListComponent)
            },
            {
                path: 'departments',
                loadComponent: () => import('../../../../admin-portal/src/app/features/departments/list/list.component').then(m => m.DepartmentsListComponent)
            },
            {
                path: 'assets',
                loadComponent: () => import('../../../../admin-portal/src/app/features/assets/list/list.component').then(m => m.AssetsListComponent)
            },
            {
                path: 'warranty-claims',
                loadComponent: () => import('../../../../admin-portal/src/app/features/warranty-claims/list/list.component').then(m => m.WarrantyClaimsListComponent)
            },
            {
                path: 'asset-reports',
                loadComponent: () => import('../../../../admin-portal/src/app/features/asset-reports/asset-reports.component').then(m => m.AssetReportsComponent)
            }
        ]
    }
];
