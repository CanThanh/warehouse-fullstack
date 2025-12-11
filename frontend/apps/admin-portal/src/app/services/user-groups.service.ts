import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface UserGroupDto {
    userId: string;
    groupId: string;
    groupName: string;
    assignedAt: Date;
    assignedBy?: string;
}

export interface GroupUserDto {
    userId: string;
    groupId: string;
    userEmail: string;
    userName: string;
    assignedAt: Date;
}

export interface AddUserToGroupRequest {
    userId: string;
    groupId: string;
    assignedBy?: string;
}

@Injectable({
    providedIn: 'root'
})
export class UserGroupsService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/user-groups`;

    addUserToGroup(request: AddUserToGroupRequest): Observable<UserGroupDto> {
        return this.http.post<UserGroupDto>(this.API_URL, request);
    }

    removeUserFromGroup(userId: string, groupId: string): Observable<string> {
        const params = new HttpParams()
            .set('userId', userId)
            .set('groupId', groupId);
        return this.http.delete<string>(this.API_URL, { params });
    }

    getUserGroups(userId: string): Observable<UserGroupDto[]> {
        return this.http.get<UserGroupDto[]>(`${this.API_URL}/users/${userId}`);
    }

    getGroupUsers(groupId: string): Observable<GroupUserDto[]> {
        return this.http.get<GroupUserDto[]>(`${this.API_URL}/groups/${groupId}`);
    }
}
