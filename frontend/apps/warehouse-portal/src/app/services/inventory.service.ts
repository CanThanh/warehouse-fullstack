import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Inventory, InventoryTransaction, GetInventoryResponse } from '@frontend/shared/models';

@Injectable({
    providedIn: 'root'
})
export class InventoryService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/warehouse/inventory`;

    getInventory(
        warehouseId?: string,
        pageNumber: number = 1,
        pageSize: number = 10,
        searchTerm?: string
    ): Observable<GetInventoryResponse> {
        let params = new HttpParams()
            .set('pageNumber', pageNumber.toString())
            .set('pageSize', pageSize.toString());

        if (warehouseId) {
            params = params.set('warehouseId', warehouseId);
        }
        if (searchTerm) {
            params = params.set('searchTerm', searchTerm);
        }

        return this.http.get<GetInventoryResponse>(this.API_URL, { params });
    }

    addStock(productId: string, warehouseId: string, quantity: number, notes?: string): Observable<void> {
        return this.http.post<void>(`${this.API_URL}/stock-in`, {
            productId,
            warehouseId,
            quantity,
            notes
        });
    }

    removeStock(productId: string, warehouseId: string, quantity: number, notes?: string): Observable<void> {
        return this.http.post<void>(`${this.API_URL}/stock-out`, {
            productId,
            warehouseId,
            quantity,
            notes
        });
    }

    transferStock(productId: string, fromWarehouseId: string, toWarehouseId: string, quantity: number, notes?: string): Observable<void> {
        return this.http.post<void>(`${this.API_URL}/transfer`, {
            productId,
            fromWarehouseId,
            toWarehouseId,
            quantity,
            notes
        });
    }

    getTransactionHistory(productId?: string, warehouseId?: string): Observable<InventoryTransaction[]> {
        let params = new HttpParams();
        if (productId) params = params.set('productId', productId);
        if (warehouseId) params = params.set('warehouseId', warehouseId);

        return this.http.get<InventoryTransaction[]>(`${environment.apiUrl}/warehouse/transactions`, { params });
    }
}
