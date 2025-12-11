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
            [currentApp]="'unified'" />
    `
})
export class AdminLayoutComponent {
    appTitle = 'Admin Portal';
    appShortTitle = 'AP';

    menuItems: MenuItem[] = [
        // Admin routes - use full paths for unified app
        { label: 'Dashboard', icon: 'pi pi-home', route: '/admin/dashboard' },
        { label: 'Users', icon: 'pi pi-users', route: '/admin/users', section: 'Admin' },
        { label: 'Roles', icon: 'pi pi-id-card', route: '/admin/roles' },
        { label: 'Groups', icon: 'pi pi-sitemap', route: '/admin/groups' },
        { label: 'Menus', icon: 'pi pi-list', route: '/admin/menus' },
        // Warehouse section - all internal routes now
        { label: 'Warehouses', icon: 'pi pi-building', route: '/warehouse/warehouses', section: 'Warehouse' },
        { label: 'Products', icon: 'pi pi-box', route: '/warehouse/products' },
        { label: 'Categories', icon: 'pi pi-tags', route: '/warehouse/categories' },
        { label: 'Inventory', icon: 'pi pi-chart-bar', route: '/warehouse/inventory' }
    ];
}
