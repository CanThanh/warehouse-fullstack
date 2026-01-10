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
            [currentApp]="'unified'" />
    `
})
export class WarehouseLayoutComponent {
    appTitle = 'Quản lý kho';
    appShortTitle = 'QLK';

    menuItems: MenuItem[] = [
        // Quản trị
        { label: 'Tổng quan', icon: 'pi pi-home', route: '/admin/dashboard' },
        { label: 'Người dùng', icon: 'pi pi-users', route: '/admin/users', section: 'Quản trị' },
        { label: 'Vai trò', icon: 'pi pi-id-card', route: '/admin/roles' },
        { label: 'Nhóm', icon: 'pi pi-sitemap', route: '/admin/groups' },
        { label: 'Menu', icon: 'pi pi-list', route: '/admin/menus' },
        // Quản lý kho
        { label: 'Kho hàng', icon: 'pi pi-building', route: '/warehouse/warehouses', section: 'Quản lý kho' },
        { label: 'Sản phẩm', icon: 'pi pi-box', route: '/warehouse/products' },
        { label: 'Danh mục SP', icon: 'pi pi-tags', route: '/warehouse/categories' },
        { label: 'Tồn kho', icon: 'pi pi-chart-bar', route: '/warehouse/inventory' },
        // Quản lý tài sản
        { label: 'Báo cáo TS', icon: 'pi pi-chart-pie', route: '/admin/asset-reports', section: 'Quản lý tài sản' },
        { label: 'Danh mục TS', icon: 'pi pi-th-large', route: '/admin/asset-categories' },
        { label: 'Phòng ban', icon: 'pi pi-building', route: '/admin/departments' },
        { label: 'Tài sản', icon: 'pi pi-box', route: '/admin/assets' },
        { label: 'Bảo hành', icon: 'pi pi-shield', route: '/admin/warranty-claims' }
    ];
}
