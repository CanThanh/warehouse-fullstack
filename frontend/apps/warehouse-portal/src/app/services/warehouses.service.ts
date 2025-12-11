import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Warehouse, GetWarehousesResponse } from '@frontend/shared/models';

@Injectable({
    providedIn: 'root'
})
export class WarehousesService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/warehouse/warehouses`;

    getWarehouses(
        pageNumber: number = 1,
        pageSize: number = 10,
        searchTerm?: string
    ): Observable<GetWarehousesResponse> {
        let params = new HttpParams()
            .set('pageNumber', pageNumber.toString())
            .set('pageSize', pageSize.toString());

        if (searchTerm) {
            params = params.set('searchTerm', searchTerm);
        }

        return this.http.get<GetWarehousesResponse>(this.API_URL, { params });
    }

    getWarehouseById(id: string): Observable<Warehouse> {
        return this.http.get<Warehouse>(`${this.API_URL}/${id}`);
    }

    createWarehouse(warehouse: Partial<Warehouse>): Observable<Warehouse> {
        return this.http.post<Warehouse>(this.API_URL, warehouse);
    }

    updateWarehouse(id: string, warehouse: Partial<Warehouse>): Observable<Warehouse> {
        return this.http.put<Warehouse>(`${this.API_URL}/${id}`, warehouse);
    }

    deleteWarehouse(id: string): Observable<void> {
        return this.http.delete<void>(`${this.API_URL}/${id}`);
    }
}
