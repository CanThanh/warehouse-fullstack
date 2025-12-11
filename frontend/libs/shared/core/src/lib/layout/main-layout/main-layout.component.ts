import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { HeaderComponent } from '../header/header.component';
import { MenuItem } from '../layout.model';

@Component({
    selector: 'lib-main-layout',
    standalone: true,
    imports: [CommonModule, RouterModule, SidebarComponent, HeaderComponent],
    templateUrl: './main-layout.component.html',
    styleUrl: './main-layout.component.css'
})
export class MainLayoutComponent {
    @Input() appTitle = 'Portal';
    @Input() appShortTitle = 'P';
    @Input() menuItems: MenuItem[] = [];
    @Input() currentApp: 'admin' | 'warehouse' | 'unified' = 'admin';

    sidebarOpen = true;

    toggleSidebar(): void {
        this.sidebarOpen = !this.sidebarOpen;
    }
}
