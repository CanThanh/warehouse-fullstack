import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { User, GetUsersResponse } from '@frontend/shared/models';

export interface CreateUserRequest {
    email: string;
    password: string;
    firstName: string;
    lastName: string;
}

export interface UpdateUserRequest {
    id: string;
    email: string;
    firstName: string;
    lastName: string;
    isActive: boolean;
}

@Injectable({
    providedIn: 'root'
})
export class UsersService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/users`;

    getUsers(
        pageNumber: number = 1,
        pageSize: number = 10,
        searchTerm?: string,
        sortBy?: string,
        sortDirection: string = 'asc'
    ): Observable<GetUsersResponse> {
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

        return this.http.get<GetUsersResponse>(this.API_URL, { params });
    }

    getUserById(id: string): Observable<User> {
        return this.http.get<User>(`${this.API_URL}/${id}`);
    }

    createUser(request: CreateUserRequest): Observable<any> {
        return this.http.post(this.API_URL, request);
    }

    updateUser(id: string, request: UpdateUserRequest): Observable<any> {
        return this.http.put(`${this.API_URL}/${id}`, request);
    }

    deleteUser(id: string): Observable<any> {
        return this.http.delete(`${this.API_URL}/${id}`);
    }
}
