import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface UserRoleDto {
    userId: string;
    roleId: string;
    roleName: string;
    assignedAt: Date;
    assignedBy?: string;
}

export interface RoleUserDto {
    userId: string;
    roleId: string;
    userEmail: string;
    userName: string;
    assignedAt: Date;
}

export interface AssignRoleToUserRequest {
    userId: string;
    roleId: string;
    assignedBy?: string;
}

@Injectable({
    providedIn: 'root'
})
export class UserRolesService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/user-roles`;

    assignRoleToUser(request: AssignRoleToUserRequest): Observable<UserRoleDto> {
        return this.http.post<UserRoleDto>(this.API_URL, request);
    }

    removeRoleFromUser(userId: string, roleId: string): Observable<string> {
        const params = new HttpParams()
            .set('userId', userId)
            .set('roleId', roleId);
        return this.http.delete<string>(this.API_URL, { params });
    }

    getUserRoles(userId: string): Observable<UserRoleDto[]> {
        return this.http.get<UserRoleDto[]>(`${this.API_URL}/users/${userId}`);
    }

    getRoleUsers(roleId: string): Observable<RoleUserDto[]> {
        return this.http.get<RoleUserDto[]>(`${this.API_URL}/roles/${roleId}`);
    }
}
