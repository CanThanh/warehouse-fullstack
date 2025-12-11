import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GroupRolesService, GroupRoleDto } from '../../services/group-roles.service';
import { GroupsService } from '../../services/groups.service';
import { RolesService } from '../../services/roles.service';
import { Group, Role } from '@frontend/shared/models';

// PrimeNG Imports
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { Select } from 'primeng/select';
import { TagModule } from 'primeng/tag';
import { ToastModule } from 'primeng/toast';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { MessageService, ConfirmationService } from 'primeng/api';

@Component({
    selector: 'app-group-roles',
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
        ConfirmDialogModule
    ],
    providers: [MessageService, ConfirmationService],
    templateUrl: './group-roles.component.html',
    styleUrl: './group-roles.component.css'
})
export class GroupRolesComponent implements OnInit {
    groups = signal<Group[]>([]);
    roles = signal<Role[]>([]);
    groupRoles = signal<GroupRoleDto[]>([]);
    selectedGroupId = signal<string | null>(null);
    selectedRoleId = signal<string | null>(null);
    showAddDialog = signal(false);
    loading = signal(false);

    // For dropdown
    selectedGroup: Group | null = null;
    selectedRole: Role | null = null;

    constructor(
        private groupRolesService: GroupRolesService,
        private groupsService: GroupsService,
        private rolesService: RolesService,
        private messageService: MessageService,
        private confirmationService: ConfirmationService
    ) { }

    ngOnInit() {
        this.loadGroups();
        this.loadRoles();
    }

    loadGroups() {
        this.loading.set(true);
        this.groupsService.getGroups().subscribe({
            next: (response) => {
                this.groups.set(response.groups);
                this.loading.set(false);
            },
            error: (error) => {
                console.error('Error loading groups:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load groups' });
                this.loading.set(false);
            }
        });
    }

    loadRoles() {
        this.rolesService.getRoles().subscribe({
            next: (response) => this.roles.set(response.roles),
            error: (error) => {
                console.error('Error loading roles:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load roles' });
            }
        });
    }

    onGroupChange(event: any) {
        if (event.value) {
            this.selectedGroupId.set(event.value.id);
            this.loadGroupRoles(event.value.id);
        } else {
            this.selectedGroupId.set(null);
            this.groupRoles.set([]);
        }
    }

    loadGroupRoles(groupId: string) {
        this.loading.set(true);
        this.groupRolesService.getGroupRoles(groupId).subscribe({
            next: (roles) => {
                this.groupRoles.set(roles);
                this.loading.set(false);
            },
            error: (error) => {
                console.error('Error loading group roles:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load group roles' });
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

    assignRoleToGroup() {
        const groupId = this.selectedGroupId();
        const roleId = this.selectedRoleId();

        if (!groupId || !roleId) return;

        this.loading.set(true);
        this.groupRolesService.assignRoleToGroup({ groupId, roleId }).subscribe({
            next: () => {
                this.loadGroupRoles(groupId);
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
        const groupId = this.selectedGroupId();
        if (!groupId) return;

        this.confirmationService.confirm({
            message: 'Are you sure you want to remove this role from the group?',
            header: 'Confirm Remove',
            icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.loading.set(true);
                this.groupRolesService.removeRoleFromGroup(groupId, roleId).subscribe({
                    next: () => {
                        this.loadGroupRoles(groupId);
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
        const assignedRoleIds = this.groupRoles().map(gr => gr.roleId);
        return this.roles().filter(role => !assignedRoleIds.includes(role.id));
    }
}
