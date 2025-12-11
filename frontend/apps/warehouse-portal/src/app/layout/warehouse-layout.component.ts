import { Component } from '@angular/core';
import { MainLayoutComponent, MenuItem } from '@frontend/shared/core';

@Component({
    selector: 'app-warehouse-layout',
    standalone: true,
    imports: [MainLayoutComponent],
    template: `
        <lib-main-layout 
            [appTitle]="appTitle" 
            [appShortTitle]="appShortTitle"
            [menuItems]="menuItems"
            [currentApp]="'warehouse'" />
    `
})
export class WarehouseLayoutComponent {
    appTitle = 'Warehouse Portal';
    appShortTitle = 'WP';

    menuItems: MenuItem[] = [
        // Admin section - external links, use full paths
        { label: 'Dashboard', icon: 'pi pi-home', route: '/dashboard' },
        { label: 'Users', icon: 'pi pi-users', route: '/admin/users', section: 'Administration' },
        { label: 'Roles', icon: 'pi pi-id-card', route: '/admin/roles' },
        { label: 'Groups', icon: 'pi pi-sitemap', route: '/admin/groups' },
        // Internal routes - relative to baseHref /warehouse/
        { label: 'Warehouses', icon: 'pi pi-building', route: '/warehouses' },
        { label: 'Products', icon: 'pi pi-box', route: '/products' },
        { label: 'Categories', icon: 'pi pi-tags', route: '/categories' },
        { label: 'Inventory', icon: 'pi pi-chart-bar', route: '/inventory' },
    ];
}
