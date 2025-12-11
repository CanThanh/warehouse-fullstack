import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface RoleMenuPermissionDto {
    roleId: string;
    menuId: string;
    menuName: string;
    canView: boolean;
    canCreate: boolean;
    canEdit: boolean;
    canDelete: boolean;
    canExport: boolean;
    canImport: boolean;
}

export interface MenuRolePermissionDto {
    menuId: string;
    roleId: string;
    roleName: string;
    canView: boolean;
    canCreate: boolean;
    canEdit: boolean;
    canDelete: boolean;
    canExport: boolean;
    canImport: boolean;
}

export interface SetRoleMenuPermissionsRequest {
    roleId: string;
    menuId: string;
    canView: boolean;
    canCreate: boolean;
    canEdit: boolean;
    canDelete: boolean;
    canExport: boolean;
    canImport: boolean;
}

export interface UserPermissionDto {
    menuName: string;
    menuRoute?: string;
    menuIcon?: string;
    parentId?: string;
    order: number;
    canView: boolean;
    canCreate: boolean;
    canEdit: boolean;
    canDelete: boolean;
    canExport: boolean;
    canImport: boolean;
}

@Injectable({
    providedIn: 'root'
})
export class PermissionsService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/role-menu-permissions`;
    private readonly PERMISSIONS_API_URL = `${environment.apiUrl}/permissions`;

    setRoleMenuPermissions(request: SetRoleMenuPermissionsRequest): Observable<RoleMenuPermissionDto> {
        return this.http.post<RoleMenuPermissionDto>(this.API_URL, request);
    }

    getRoleMenuPermissions(roleId: string): Observable<RoleMenuPermissionDto[]> {
        return this.http.get<RoleMenuPermissionDto[]>(`${this.API_URL}/roles/${roleId}`);
    }

    getMenuRolePermissions(menuId: string): Observable<MenuRolePermissionDto[]> {
        return this.http.get<MenuRolePermissionDto[]>(`${this.API_URL}/menus/${menuId}`);
    }

    deleteRoleMenuPermission(roleId: string, menuId: string): Observable<string> {
        const params = new HttpParams()
            .set('roleId', roleId)
            .set('menuId', menuId);
        return this.http.delete<string>(this.API_URL, { params });
    }

    getUserPermissions(userId: string): Observable<UserPermissionDto[]> {
        return this.http.get<UserPermissionDto[]>(`${this.PERMISSIONS_API_URL}/users/${userId}`);
    }
}
