import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Menu, GetMenusResponse } from '@frontend/shared/models';

export interface CreateMenuRequest {
    name: string;
    route?: string;
    icon?: string;
    parentId?: string;
    order: number;
    isActive: boolean;
}

export interface UpdateMenuRequest {
    id: string;
    name: string;
    route?: string;
    icon?: string;
    parentId?: string;
    order: number;
    isActive: boolean;
}

@Injectable({
    providedIn: 'root'
})
export class MenusService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/menus`;

    getMenus(
        pageNumber: number = 1,
        pageSize: number = 10,
        searchTerm?: string,
        sortBy?: string,
        sortDirection: string = 'asc'
    ): Observable<GetMenusResponse> {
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

        return this.http.get<GetMenusResponse>(this.API_URL, { params });
    }

    getMenuById(id: string): Observable<Menu> {
        return this.http.get<Menu>(`${this.API_URL}/${id}`);
    }

    createMenu(request: CreateMenuRequest): Observable<Menu> {
        return this.http.post<Menu>(this.API_URL, request);
    }

    updateMenu(id: string, request: UpdateMenuRequest): Observable<Menu> {
        return this.http.put<Menu>(`${this.API_URL}/${id}`, request);
    }

    deleteMenu(id: string): Observable<any> {
        return this.http.delete(`${this.API_URL}/${id}`);
    }
}
