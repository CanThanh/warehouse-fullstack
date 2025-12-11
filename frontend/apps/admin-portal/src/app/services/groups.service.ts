import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Group, GetGroupsResponse } from '@frontend/shared/models';

export interface CreateGroupRequest {
    name: string;
    description?: string;
}

export interface UpdateGroupRequest {
    id: string;
    name: string;
    description?: string;
}

@Injectable({
    providedIn: 'root'
})
export class GroupsService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/groups`;

    getGroups(
        pageNumber: number = 1,
        pageSize: number = 10,
        searchTerm?: string,
        sortBy?: string,
        sortDirection: string = 'asc'
    ): Observable<GetGroupsResponse> {
        let params = new HttpParams()
            .set('pageNumber', pageNumber.toString())
            .set('pageSize', pageSize.toString())
            .set('sortDirection', sortDirection);

        if (searchTerm) {
            params = params.set('searchTerm', searchTerm);
        }
        if (sortBy) {
            params = params.set('sortBy', sortBy);
        }

        return this.http.get<GetGroupsResponse>(this.API_URL, { params });
    }

    getGroupById(id: string): Observable<Group> {
        return this.http.get<Group>(`${this.API_URL}/${id}`);
    }

    createGroup(request: CreateGroupRequest): Observable<Group> {
        return this.http.post<Group>(this.API_URL, request);
    }

    updateGroup(id: string, request: UpdateGroupRequest): Observable<Group> {
        return this.http.put<Group>(`${this.API_URL}/${id}`, request);
    }

    deleteGroup(id: string): Observable<any> {
        return this.http.delete(`${this.API_URL}/${id}`);
    }
}
