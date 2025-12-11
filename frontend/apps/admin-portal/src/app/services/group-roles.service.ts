import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface GroupRoleDto {
    groupId: string;
    roleId: string;
    roleName: string;
    assignedAt: Date;
    assignedBy?: string;
}

export interface RoleGroupDto {
    groupId: string;
    roleId: string;
    groupName: string;
    assignedAt: Date;
}

export interface AssignRoleToGroupRequest {
    groupId: string;
    roleId: string;
    assignedBy?: string;
}

@Injectable({
    providedIn: 'root'
})
export class GroupRolesService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/group-roles`;

    assignRoleToGroup(request: AssignRoleToGroupRequest): Observable<GroupRoleDto> {
        return this.http.post<GroupRoleDto>(this.API_URL, request);
    }

    removeRoleFromGroup(groupId: string, roleId: string): Observable<string> {
        const params = new HttpParams()
            .set('groupId', groupId)
            .set('roleId', roleId);
        return this.http.delete<string>(this.API_URL, { params });
    }

    getGroupRoles(groupId: string): Observable<GroupRoleDto[]> {
        return this.http.get<GroupRoleDto[]>(`${this.API_URL}/groups/${groupId}`);
    }

    getRoleGroups(roleId: string): Observable<RoleGroupDto[]> {
        return this.http.get<RoleGroupDto[]>(`${this.API_URL}/roles/${roleId}`);
    }
}
