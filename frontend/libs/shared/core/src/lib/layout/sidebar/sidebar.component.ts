import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MenuItem } from '../layout.model';

@Component({
    selector: 'lib-sidebar',
    standalone: true,
    imports: [CommonModule, RouterModule],
    templateUrl: './sidebar.component.html',
    styleUrl: './sidebar.component.css'
})
export class SidebarComponent {
    @Input() isOpen = true;
    @Input() appTitle = 'Portal';
    @Input() appShortTitle = 'P';
    @Input() menuItems: MenuItem[] = [];
    @Input() currentApp: 'admin' | 'warehouse' | 'unified' = 'admin';
    @Output() toggleSidebar = new EventEmitter<void>();

    getCurrentSection(index: number): string | undefined {
        const item = this.menuItems[index];
        const prevItem = this.menuItems[index - 1];
        if (item.section && item.section !== prevItem?.section) {
            return item.section;
        }
        return undefined;
    }

    // Check if route leads to a different app (needs full page navigation)
    // In 'unified' mode, all routes are internal (using routerLink)
    isExternalRoute(route: string): boolean {
        // External HTTP links always use href
        if (route.startsWith('http')) return true;

        // In unified mode, all internal routes use routerLink
        if (this.currentApp === 'unified') return false;

        // In separate app mode, cross-app links need full page navigation
        if (this.currentApp === 'admin' && route.startsWith('/warehouse')) return true;
        if (this.currentApp === 'warehouse' && route.startsWith('/admin')) return true;
        return false;
    }
}
