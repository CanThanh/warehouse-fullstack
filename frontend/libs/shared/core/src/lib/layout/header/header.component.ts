import { Component, Output, EventEmitter, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthStateService } from '../../auth/auth-state.service';
import { AuthService } from '../../auth/auth.service';
import { AvatarModule } from 'primeng/avatar';
import { ButtonModule } from 'primeng/button';

@Component({
    selector: 'lib-header',
    standalone: true,
    imports: [CommonModule, AvatarModule, ButtonModule],
    templateUrl: './header.component.html',
    styleUrl: './header.component.css'
})
export class HeaderComponent {
    @Output() toggleSidebar = new EventEmitter<void>();

    private readonly authState = inject(AuthStateService);
    private readonly authService = inject(AuthService);
    private readonly router = inject(Router);

    dropdownOpen = false;

    get user() {
        return this.authState.user();
    }

    get userName(): string {
        const user = this.user;
        return user ? `${user.firstName} ${user.lastName}` : 'User';
    }

    get userEmail(): string {
        return this.user?.email || '';
    }

    get userInitials(): string {
        const user = this.user;
        if (!user) return 'U';
        return `${user.firstName?.[0] || ''}${user.lastName?.[0] || ''}`.toUpperCase();
    }

    toggleDropdown(): void {
        this.dropdownOpen = !this.dropdownOpen;
    }

    logout(): void {
        this.authService.logout();
        this.router.navigate(['/login']);
    }
}
