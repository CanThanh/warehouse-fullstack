import { Component } from '@angular/core';
import { MainLayoutComponent, MenuItem } from '@frontend/shared/core';

@Component({
    selector: 'app-admin-layout',
    standalone: true,
    imports: [MainLayoutComponent],
    template: `
        <lib-main-layout 
            [appTitle]="appTitle" 
            [appShortTitle]="appShortTitle"
            [menuItems]="menuItems"
            [currentApp]="'admin'" />
    `
})
export class AdminLayoutComponent {
    appTitle = 'Admin Portal';
    appShortTitle = 'AP';

    menuItems: MenuItem[] = [
        // Internal routes - relative to baseHref /admin/
        { label: 'Dashboard', icon: 'pi pi-home', route: '/dashboard' },
        { label: 'Users', icon: 'pi pi-users', route: '/users' },
        { label: 'Roles', icon: 'pi pi-id-card', route: '/roles' },
        { label: 'Groups', icon: 'pi pi-sitemap', route: '/groups' },
        { label: 'Menus', icon: 'pi pi-list', route: '/menus' },
        // Warehouse section - external links, use full paths
        { label: 'Warehouses', icon: 'pi pi-building', route: '/warehouse/warehouses', section: 'Warehouse' },
        { label: 'Products', icon: 'pi pi-box', route: '/warehouse/products' },
        { label: 'Categories', icon: 'pi pi-tags', route: '/warehouse/categories' },
        { label: 'Inventory', icon: 'pi pi-chart-bar', route: '/warehouse/inventory' }
    ];
}
