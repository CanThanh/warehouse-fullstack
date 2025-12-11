import { Component, ViewChild, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DialogModule } from 'primeng/dialog';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { SelectModule } from 'primeng/select';
import { ToastModule } from 'primeng/toast';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { MessageService, ConfirmationService } from 'primeng/api';
import { User, Role, Group, UserRoleDto, UserGroupDto } from '@frontend/shared/models';
import { UserRolesService } from '../../../services/user-roles.service';
import { UserGroupsService } from '../../../services/user-groups.service';
import { RolesService } from '../../../services/roles.service';
import { GroupsService } from '../../../services/groups.service';

@Component({
    selector: 'app-user-permissions',
    standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, TableModule, ButtonModule, SelectModule, ToastModule, ConfirmDialogModule],
    providers: [MessageService, ConfirmationService],
    templateUrl: './permissions.component.html',
    styleUrl: './permissions.component.css'
})
export class UserPermissionsComponent {
    visible = false;
    selectedUser: User | null = null;
    loading = signal(false);
    activeTab = 'roles'; // 'roles' | 'groups'

    // Roles tab
    userRoles = signal<UserRoleDto[]>([]);
    allRoles: Role[] = [];
    selectedRoleId = '';

    // Groups tab
    userGroups = signal<UserGroupDto[]>([]);
    allGroups: Group[] = [];
    selectedGroupId = '';

    constructor(
        private userRolesService: UserRolesService,
        private userGroupsService: UserGroupsService,
        private rolesService: RolesService,
        private groupsService: GroupsService,
        private messageService: MessageService,
        private confirmationService: ConfirmationService
    ) { }

    show(user: User) {
        this.selectedUser = user;
        this.visible = true;
        this.loadData();
    }

    hide() {
        this.visible = false;
        this.selectedUser = null;
    }

    loadData() {
        if (!this.selectedUser) return;
        this.loading.set(true);

        // Load user roles
        this.userRolesService.getUserRoles(this.selectedUser.id).subscribe({
            next: (roles) => this.userRoles.set(roles),
            error: () => this.messageService.add({ severity: 'error', detail: 'Failed to load roles' })
        });

        // Load user groups
        this.userGroupsService.getUserGroups(this.selectedUser.id).subscribe({
            next: (groups) => this.userGroups.set(groups),
            error: () => this.messageService.add({ severity: 'error', detail: 'Failed to load groups' })
        });

        // Load all roles
        this.rolesService.getRoles(1, 100).subscribe({
            next: (res) => this.allRoles = res.roles
        });

        // Load all groups
        this.groupsService.getGroups(1, 100).subscribe({
            next: (res) => { this.allGroups = res.groups; this.loading.set(false); }
        });
    }

    getAvailableRoles(): Role[] {
        const assignedIds = this.userRoles().map(r => r.roleId);
        return this.allRoles.filter(r => !assignedIds.includes(r.id));
    }

    getAvailableGroups(): Group[] {
        const assignedIds = this.userGroups().map(g => g.groupId);
        return this.allGroups.filter(g => !assignedIds.includes(g.id));
    }

    assignRole() {
        if (!this.selectedUser || !this.selectedRoleId) return;
        this.loading.set(true);
        this.userRolesService.assignRoleToUser({ userId: this.selectedUser.id, roleId: this.selectedRoleId }).subscribe({
            next: () => {
                this.messageService.add({ severity: 'success', detail: 'Role assigned' });
                this.selectedRoleId = '';
                this.loadData();
            },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed' }); this.loading.set(false); }
        });
    }

    removeRole(roleId: string) {
        if (!this.selectedUser) return;
        this.confirmationService.confirm({
            message: 'Remove this role?', header: 'Confirm', icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.loading.set(true);
                this.userRolesService.removeRoleFromUser(this.selectedUser!.id, roleId).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', detail: 'Removed' }); this.loadData(); },
                    error: () => { this.messageService.add({ severity: 'error', detail: 'Failed' }); this.loading.set(false); }
                });
            }
        });
    }

    assignGroup() {
        if (!this.selectedUser || !this.selectedGroupId) return;
        this.loading.set(true);
        this.userGroupsService.addUserToGroup({ userId: this.selectedUser.id, groupId: this.selectedGroupId }).subscribe({
            next: () => {
                this.messageService.add({ severity: 'success', detail: 'Group assigned' });
                this.selectedGroupId = '';
                this.loadData();
            },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed' }); this.loading.set(false); }
        });
    }

    removeGroup(groupId: string) {
        if (!this.selectedUser) return;
        this.confirmationService.confirm({
            message: 'Remove from this group?', header: 'Confirm', icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.loading.set(true);
                this.userGroupsService.removeUserFromGroup(this.selectedUser!.id, groupId).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', detail: 'Removed' }); this.loadData(); },
                    error: () => { this.messageService.add({ severity: 'error', detail: 'Failed' }); this.loading.set(false); }
                });
            }
        });
    }
}
