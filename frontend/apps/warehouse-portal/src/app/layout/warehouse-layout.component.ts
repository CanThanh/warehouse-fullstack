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
    appTitle = 'Quản lý kho';
    appShortTitle = 'QLK';

    menuItems: MenuItem[] = [
        // Quản trị
        { label: 'Tổng quan', icon: 'pi pi-home', route: '/dashboard' },
        { label: 'Người dùng', icon: 'pi pi-users', route: '/admin/users', section: 'Quản trị' },
        { label: 'Vai trò', icon: 'pi pi-id-card', route: '/admin/roles' },
        { label: 'Nhóm', icon: 'pi pi-sitemap', route: '/admin/groups' },
        // Quản lý kho
        { label: 'Kho hàng', icon: 'pi pi-building', route: '/warehouses', section: 'Quản lý kho' },
        { label: 'Sản phẩm', icon: 'pi pi-box', route: '/products' },
        { label: 'Danh mục SP', icon: 'pi pi-tags', route: '/categories' },
        { label: 'Tồn kho', icon: 'pi pi-chart-bar', route: '/inventory' }
    ];
}
