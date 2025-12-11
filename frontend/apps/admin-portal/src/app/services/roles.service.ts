import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Role, GetRolesResponse } from '@frontend/shared/models';

export interface CreateRoleRequest {
    name: string;
    description?: string;
}

export interface UpdateRoleRequest {
    id: string;
    name: string;
    description?: string;
}

@Injectable({
    providedIn: 'root'
})
export class RolesService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/roles`;

    getRoles(
        pageNumber: number = 1,
        pageSize: number = 10,
        searchTerm?: string,
        sortBy?: string,
        sortDirection: string = 'asc'
    ): Observable<GetRolesResponse> {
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

        return this.http.get<GetRolesResponse>(this.API_URL, { params });
    }

    getRoleById(id: string): Observable<Role> {
        return this.http.get<Role>(`${this.API_URL}/${id}`);
    }

    createRole(request: CreateRoleRequest): Observable<Role> {
        return this.http.post<Role>(this.API_URL, request);
    }

    updateRole(id: string, request: UpdateRoleRequest): Observable<Role> {
        return this.http.put<Role>(`${this.API_URL}/${id}`, request);
    }

    deleteRole(id: string): Observable<any> {
        return this.http.delete(`${this.API_URL}/${id}`);
    }
}
