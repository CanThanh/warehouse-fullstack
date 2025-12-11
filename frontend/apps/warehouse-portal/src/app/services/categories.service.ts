import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Category, GetCategoriesResponse } from '@frontend/shared/models';

@Injectable({
    providedIn: 'root'
})
export class CategoriesService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/warehouse/categories`;

    getCategories(
        pageNumber: number = 1,
        pageSize: number = 10,
        searchTerm?: string
    ): Observable<GetCategoriesResponse> {
        let params = new HttpParams()
            .set('pageNumber', pageNumber.toString())
            .set('pageSize', pageSize.toString());

        if (searchTerm) {
            params = params.set('searchTerm', searchTerm);
        }

        return this.http.get<GetCategoriesResponse>(this.API_URL, { params });
    }

    getCategoryById(id: string): Observable<Category> {
        return this.http.get<Category>(`${this.API_URL}/${id}`);
    }

    createCategory(category: Partial<Category>): Observable<Category> {
        return this.http.post<Category>(this.API_URL, category);
    }

    updateCategory(id: string, category: Partial<Category>): Observable<Category> {
        return this.http.put<Category>(`${this.API_URL}/${id}`, category);
    }

    deleteCategory(id: string): Observable<void> {
        return this.http.delete<void>(`${this.API_URL}/${id}`);
    }
}
