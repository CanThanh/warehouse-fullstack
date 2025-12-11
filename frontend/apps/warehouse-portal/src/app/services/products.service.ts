import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Product, GetProductsResponse } from '@frontend/shared/models';

@Injectable({
    providedIn: 'root'
})
export class ProductsService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/warehouse/products`;

    getProducts(
        pageNumber: number = 1,
        pageSize: number = 10,
        searchTerm?: string
    ): Observable<GetProductsResponse> {
        let params = new HttpParams()
            .set('pageNumber', pageNumber.toString())
            .set('pageSize', pageSize.toString());

        if (searchTerm) {
            params = params.set('searchTerm', searchTerm);
        }

        return this.http.get<GetProductsResponse>(this.API_URL, { params });
    }

    getProductById(id: string): Observable<Product> {
        return this.http.get<Product>(`${this.API_URL}/${id}`);
    }

    createProduct(product: Partial<Product>): Observable<Product> {
        return this.http.post<Product>(this.API_URL, product);
    }

    updateProduct(id: string, product: Partial<Product>): Observable<Product> {
        return this.http.put<Product>(`${this.API_URL}/${id}`, product);
    }

    deleteProduct(id: string): Observable<void> {
        return this.http.delete<void>(`${this.API_URL}/${id}`);
    }
}
