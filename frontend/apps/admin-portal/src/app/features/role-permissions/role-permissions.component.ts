import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PermissionsService, RoleMenuPermissionDto } from '../../services/permissions.service';
import { RolesService } from '../../services/roles.service';
import { MenusService } from '../../services/menus.service';
import { Role, Menu } from '@frontend/shared/models';

// PrimeNG Imports
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { Select } from 'primeng/select';
import { CheckboxModule } from 'primeng/checkbox';
import { ToastModule } from 'primeng/toast';
import { TagModule } from 'primeng/tag';
import { MessageService } from 'primeng/api';

interface PermissionMatrix {
    [menuId: string]: {
        menuName: string;
        canView: boolean;
        canCreate: boolean;
        canEdit: boolean;
        canDelete: boolean;
        canExport: boolean;
        canImport: boolean;
    };
}

@Component({
    selector: 'app-role-permissions',
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        TableModule,
        ButtonModule,
        Select,
        CheckboxModule,
        ToastModule,
        TagModule
    ],
    providers: [MessageService],
    templateUrl: './role-permissions.component.html',
    styleUrl: './role-permissions.component.css'
})
export class RolePermissionsComponent implements OnInit {
    roles = signal<Role[]>([]);
    menus = signal<Menu[]>([]);
    permissions = signal<PermissionMatrix>({});
    selectedRoleId = signal<string | null>(null);
    loading = signal(false);
    saving = signal(false);

    selectedRole: Role | null = null;

    constructor(
        private permissionsService: PermissionsService,
        private rolesService: RolesService,
        private menusService: MenusService,
        private messageService: MessageService
    ) { }

    ngOnInit() {
        this.loadRoles();
        this.loadMenus();
    }

    loadRoles() {
        this.rolesService.getRoles().subscribe({
            next: (response) => {
                this.roles.set(response.roles);
            },
            error: (error) => {
                console.error('Error loading roles:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load roles' });
            }
        });
    }

    loadMenus() {
        this.menusService.getMenus().subscribe({
            next: (response) => {
                this.menus.set(response.menus);
                this.initializePermissions();
            },
            error: (error) => {
                console.error('Error loading menus:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load menus' });
            }
        });
    }

    initializePermissions() {
        const matrix: PermissionMatrix = {};
        this.menus().forEach(menu => {
            matrix[menu.id] = {
                menuName: menu.name,
                canView: false,
                canCreate: false,
                canEdit: false,
                canDelete: false,
                canExport: false,
                canImport: false
            };
        });
        this.permissions.set(matrix);
    }

    onRoleChange(event: any) {
        if (event.value) {
            this.selectedRoleId.set(event.value.id);
            this.loadRolePermissions(event.value.id);
        } else {
            this.selectedRoleId.set(null);
            this.initializePermissions();
        }
    }

    loadRolePermissions(roleId: string) {
        this.loading.set(true);
        this.permissionsService.getRoleMenuPermissions(roleId).subscribe({
            next: (rolePermissions) => {
                const matrix = { ...this.permissions() };

                // Reset all permissions
                Object.keys(matrix).forEach(menuId => {
                    matrix[menuId] = {
                        ...matrix[menuId],
                        canView: false,
                        canCreate: false,
                        canEdit: false,
                        canDelete: false,
                        canExport: false,
                        canImport: false
                    };
                });

                // Apply loaded permissions
                rolePermissions.forEach(perm => {
                    if (matrix[perm.menuId]) {
                        matrix[perm.menuId] = {
                            menuName: perm.menuName,
                            canView: perm.canView,
                            canCreate: perm.canCreate,
                            canEdit: perm.canEdit,
                            canDelete: perm.canDelete,
                            canExport: perm.canExport,
                            canImport: perm.canImport
                        };
                    }
                });

                this.permissions.set(matrix);
                this.loading.set(false);
            },
            error: (error) => {
                console.error('Error loading permissions:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load permissions' });
                this.loading.set(false);
            }
        });
    }

    savePermissions(menuId: string) {
        const roleId = this.selectedRoleId();
        if (!roleId) return;

        const perm = this.permissions()[menuId];
        this.saving.set(true);

        this.permissionsService.setRoleMenuPermissions({
            roleId,
            menuId,
            canView: perm.canView,
            canCreate: perm.canCreate,
            canEdit: perm.canEdit,
            canDelete: perm.canDelete,
            canExport: perm.canExport,
            canImport: perm.canImport
        }).subscribe({
            next: () => {
                this.saving.set(false);
                this.messageService.add({ severity: 'success', summary: 'Success', detail: 'Permissions saved successfully' });
            },
            error: (error) => {
                console.error('Error saving permissions:', error);
                this.saving.set(false);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to save permissions' });
            }
        });
    }

    togglePermission(menuId: string, permission: keyof Omit<PermissionMatrix[string], 'menuName'>) {
        const matrix = { ...this.permissions() };
        matrix[menuId] = {
            ...matrix[menuId],
            [permission]: !matrix[menuId][permission]
        };
        this.permissions.set(matrix);
    }
}
