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
    appTitle = 'Quản trị hệ thống';
    appShortTitle = 'QT';

    menuItems: MenuItem[] = [
        // Quản trị
        { label: 'Tổng quan', icon: 'pi pi-home', route: '/dashboard' },
        { label: 'Người dùng', icon: 'pi pi-users', route: '/users' },
        { label: 'Vai trò', icon: 'pi pi-id-card', route: '/roles' },
        { label: 'Nhóm', icon: 'pi pi-sitemap', route: '/groups' },
        { label: 'Menu', icon: 'pi pi-list', route: '/menus' },
        // Quản lý kho
        { label: 'Kho hàng', icon: 'pi pi-building', route: '/warehouse/warehouses', section: 'Quản lý kho' },
        { label: 'Sản phẩm', icon: 'pi pi-box', route: '/warehouse/products' },
        { label: 'Danh mục SP', icon: 'pi pi-tags', route: '/warehouse/categories' },
        { label: 'Tồn kho', icon: 'pi pi-chart-bar', route: '/warehouse/inventory' },
        // Quản lý tài sản
        { label: 'Báo cáo TS', icon: 'pi pi-chart-pie', route: '/asset-reports', section: 'Quản lý tài sản' },
        { label: 'Danh mục TS', icon: 'pi pi-th-large', route: '/asset-categories' },
        { label: 'Phòng ban', icon: 'pi pi-building', route: '/departments' },
        { label: 'Tài sản', icon: 'pi pi-box', route: '/assets' },
        { label: 'Bảo hành', icon: 'pi pi-shield', route: '/warranty-claims' }
    ];
}
