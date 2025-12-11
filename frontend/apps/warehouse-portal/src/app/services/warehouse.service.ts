import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
    Warehouse,
    Category,
    Product,
    Inventory,
    InventoryTransaction,
    GetWarehousesResponse,
    GetCategoriesResponse,
    GetProductsResponse,
    GetInventoryResponse
} from '@frontend/shared/models';

@Injectable({
    providedIn: 'root'
})
export class WarehouseService {
    private readonly http = inject(HttpClient);
    private readonly API_URL = `${environment.apiUrl}/warehouse`;

    // Warehouse endpoints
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

        return this.http.get<GetWarehousesResponse>(`${this.API_URL}/warehouses`, { params });
    }

    getWarehouseById(id: string): Observable<Warehouse> {
        return this.http.get<Warehouse>(`${this.API_URL}/warehouses/${id}`);
    }

    createWarehouse(warehouse: Partial<Warehouse>): Observable<Warehouse> {
        return this.http.post<Warehouse>(`${this.API_URL}/warehouses`, warehouse);
    }

    updateWarehouse(id: string, warehouse: Partial<Warehouse>): Observable<Warehouse> {
        return this.http.put<Warehouse>(`${this.API_URL}/warehouses/${id}`, warehouse);
    }

    deleteWarehouse(id: string): Observable<void> {
        return this.http.delete<void>(`${this.API_URL}/warehouses/${id}`);
    }

    // Category endpoints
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

        return this.http.get<GetCategoriesResponse>(`${this.API_URL}/categories`, { params });
    }

    getCategoryById(id: string): Observable<Category> {
        return this.http.get<Category>(`${this.API_URL}/categories/${id}`);
    }

    createCategory(category: Partial<Category>): Observable<Category> {
        return this.http.post<Category>(`${this.API_URL}/categories`, category);
    }

    updateCategory(id: string, category: Partial<Category>): Observable<Category> {
        return this.http.put<Category>(`${this.API_URL}/categories/${id}`, category);
    }

    deleteCategory(id: string): Observable<void> {
        return this.http.delete<void>(`${this.API_URL}/categories/${id}`);
    }

    // Product endpoints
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

        return this.http.get<GetProductsResponse>(`${this.API_URL}/products`, { params });
    }

    getProductById(id: string): Observable<Product> {
        return this.http.get<Product>(`${this.API_URL}/products/${id}`);
    }

    createProduct(product: Partial<Product>): Observable<Product> {
        return this.http.post<Product>(`${this.API_URL}/products`, product);
    }

    updateProduct(id: string, product: Partial<Product>): Observable<Product> {
        return this.http.put<Product>(`${this.API_URL}/products/${id}`, product);
    }

    deleteProduct(id: string): Observable<void> {
        return this.http.delete<void>(`${this.API_URL}/products/${id}`);
    }

    // Inventory endpoints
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

        return this.http.get<GetInventoryResponse>(`${this.API_URL}/inventory`, { params });
    }

    addStock(productId: string, warehouseId: string, quantity: number, notes?: string): Observable<void> {
        return this.http.post<void>(`${this.API_URL}/inventory/stock-in`, {
            productId,
            warehouseId,
            quantity,
            notes
        });
    }

    removeStock(productId: string, warehouseId: string, quantity: number, notes?: string): Observable<void> {
        return this.http.post<void>(`${this.API_URL}/inventory/stock-out`, {
            productId,
            warehouseId,
            quantity,
            notes
        });
    }

    transferStock(productId: string, fromWarehouseId: string, toWarehouseId: string, quantity: number, notes?: string): Observable<void> {
        return this.http.post<void>(`${this.API_URL}/inventory/transfer`, {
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

        return this.http.get<InventoryTransaction[]>(`${this.API_URL}/transactions`, { params });
    }
}
