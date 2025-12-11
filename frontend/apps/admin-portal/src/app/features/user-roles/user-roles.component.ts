import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserRolesService, UserRoleDto } from '../../services/user-roles.service';
import { RolesService } from '../../services/roles.service';
import { UsersService } from '../../services/users.service';
import { User, Role } from '@frontend/shared/models';

// PrimeNG Imports
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { Select } from 'primeng/select';
import { TagModule } from 'primeng/tag';
import { ToastModule } from 'primeng/toast';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { AvatarModule } from 'primeng/avatar';
import { MessageService, ConfirmationService } from 'primeng/api';

@Component({
    selector: 'app-user-roles',
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        TableModule,
        ButtonModule,
        DialogModule,
        Select,
        TagModule,
        ToastModule,
        ConfirmDialogModule,
        AvatarModule
    ],
    providers: [MessageService, ConfirmationService],
    templateUrl: './user-roles.component.html',
    styleUrl: './user-roles.component.css'
})
export class UserRolesComponent implements OnInit {
    users = signal<User[]>([]);
    roles = signal<Role[]>([]);
    userRoles = signal<UserRoleDto[]>([]);
    selectedUserId = signal<string | null>(null);
    selectedRoleId = signal<string | null>(null);
    showAddDialog = signal(false);
    loading = signal(false);

    selectedUser: User | null = null;
    selectedRole: Role | null = null;

    constructor(
        private userRolesService: UserRolesService,
        private rolesService: RolesService,
        private usersService: UsersService,
        private messageService: MessageService,
        private confirmationService: ConfirmationService
    ) { }

    ngOnInit() {
        this.loadUsers();
        this.loadRoles();
    }

    loadUsers() {
        this.usersService.getUsers(1, 100).subscribe({
            next: (response) => this.users.set(response.users),
            error: (error) => {
                console.error('Error loading users:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load users' });
            }
        });
    }

    loadRoles() {
        this.loading.set(true);
        this.rolesService.getRoles().subscribe({
            next: (response) => {
                this.roles.set(response.roles);
                this.loading.set(false);
            },
            error: (error) => {
                console.error('Error loading roles:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load roles' });
                this.loading.set(false);
            }
        });
    }

    onUserChange(event: any) {
        if (event.value) {
            this.selectedUserId.set(event.value.id);
            this.loadUserRoles(event.value.id);
        } else {
            this.selectedUserId.set(null);
            this.userRoles.set([]);
        }
    }

    loadUserRoles(userId: string) {
        this.loading.set(true);
        this.userRolesService.getUserRoles(userId).subscribe({
            next: (roles) => {
                this.userRoles.set(roles);
                this.loading.set(false);
            },
            error: (error) => {
                console.error('Error loading user roles:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load user roles' });
                this.loading.set(false);
            }
        });
    }

    openAddDialog() {
        this.selectedRole = null;
        this.showAddDialog.set(true);
    }

    closeAddDialog() {
        this.showAddDialog.set(false);
        this.selectedRole = null;
        this.selectedRoleId.set(null);
    }

    onRoleSelect(event: any) {
        if (event.value) {
            this.selectedRoleId.set(event.value.id);
        }
    }

    assignRoleToUser() {
        const userId = this.selectedUserId();
        const roleId = this.selectedRoleId();

        if (!userId || !roleId) return;

        this.loading.set(true);
        this.userRolesService.assignRoleToUser({ userId, roleId }).subscribe({
            next: () => {
                this.loadUserRoles(userId);
                this.closeAddDialog();
                this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Role assigned successfully' });
                this.loading.set(false);
            },
            error: (error) => {
                console.error('Error assigning role:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to assign role' });
                this.loading.set(false);
            }
        });
    }

    removeRole(roleId: string) {
        const userId = this.selectedUserId();
        if (!userId) return;

        this.confirmationService.confirm({
            message: 'Are you sure you want to remove this role from the user?',
            header: 'Confirm Remove',
            icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.loading.set(true);
                this.userRolesService.removeRoleFromUser(userId, roleId).subscribe({
                    next: () => {
                        this.loadUserRoles(userId);
                        this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Role removed successfully' });
                        this.loading.set(false);
                    },
                    error: (error) => {
                        console.error('Error removing role:', error);
                        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to remove role' });
                        this.loading.set(false);
                    }
                });
            }
        });
    }

    getAvailableRoles(): Role[] {
        const assignedRoleIds = this.userRoles().map(ur => ur.roleId);
        return this.roles().filter(role => !assignedRoleIds.includes(role.id));
    }
}
