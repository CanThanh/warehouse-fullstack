import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

// Asset interfaces
export interface AssetCategory {
    id: string;
    code: string;
    name: string;
    description?: string;
    parentId?: string;
    parentName?: string;
    defaultUsefulLifeMonths: number;
    defaultDepreciationMethod: number;
    depreciationRate: number;
    displayOrder: number;
    isActive: boolean;
    createdAt: string;
    updatedAt?: string;
}

export interface Department {
    id: string;
    code: string;
    name: string;
    description?: string;
    parentId?: string;
    parentName?: string;
    address?: string;
    phoneNumber?: string;
    email?: string;
    managerName?: string;
    displayOrder: number;
    isActive: boolean;
    createdAt: string;
    updatedAt?: string;
}

export interface Asset {
    id: string;
    code: string;
    name: string;
    description?: string;
    categoryId: string;
    categoryName?: string;
    departmentId: string;
    departmentName?: string;
    originalValue: number;
    currentValue: number;
    accumulatedDepreciation: number;
    acquisitionDate: string;
    usageStartDate?: string;
    serialNumber?: string;
    model?: string;
    manufacturer?: string;
    location?: string;
    status: number;
    usefulLifeMonths: number;
    depreciationMethod: number;
    depreciationRate: number;
    quantity: number;
    unit?: string;
    barcode?: string;
    warrantyMonths?: number;
    warrantyEndDate?: string;
    createdAt: string;
    updatedAt?: string;
}

export interface WarrantyClaim {
    id: string;
    assetId: string;
    assetCode: string;
    assetName: string;
    claimNumber: string;
    claimDate: string;
    issueDescription: string;
    status: number;
    resolution?: string;
    resolvedDate?: string;
    serviceProvider?: string;
    cost: number;
    notes?: string;
}

export interface AssetDashboard {
    totalAssets: number;
    totalOriginalValue: number;
    totalCurrentValue: number;
    totalDepreciation: number;
    activeAssets: number;
    underRepairAssets: number;
    disposedAssets: number;
    expiringWarrantyAssets: number;
    topCategories: { id: string; name: string; assetCount: number; totalValue: number }[];
    topDepartments: { id: string; name: string; assetCount: number; totalValue: number }[];
}

export interface PagedResponse<T> {
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
}

export interface AssetCategoriesResponse extends PagedResponse<AssetCategory> {
    categories: AssetCategory[];
}

export interface DepartmentsResponse extends PagedResponse<Department> {
    departments: Department[];
}

export interface AssetsResponse extends PagedResponse<Asset> {
    assets: Asset[];
}

export interface WarrantyClaimsResponse extends PagedResponse<WarrantyClaim> {
    claims: WarrantyClaim[];
}

@Injectable({ providedIn: 'root' })
export class AssetService {
    private http = inject(HttpClient);
    private baseUrl = `${environment.apiUrl}/asset`;

    // Asset Categories
    getCategories(pageNumber = 1, pageSize = 10, searchTerm?: string): Observable<AssetCategoriesResponse> {
        let params = new HttpParams().set('pageNumber', pageNumber).set('pageSize', pageSize);
        if (searchTerm) params = params.set('searchTerm', searchTerm);
        return this.http.get<AssetCategoriesResponse>(`${this.baseUrl}/categories`, { params });
    }

    createCategory(data: Partial<AssetCategory>): Observable<AssetCategory> {
        return this.http.post<AssetCategory>(`${this.baseUrl}/categories`, data);
    }

    updateCategory(id: string, data: Partial<AssetCategory>): Observable<AssetCategory> {
        return this.http.put<AssetCategory>(`${this.baseUrl}/categories/${id}`, { ...data, id });
    }

    deleteCategory(id: string): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/categories/${id}`);
    }

    // Departments
    getDepartments(pageNumber = 1, pageSize = 10, searchTerm?: string): Observable<DepartmentsResponse> {
        let params = new HttpParams().set('pageNumber', pageNumber).set('pageSize', pageSize);
        if (searchTerm) params = params.set('searchTerm', searchTerm);
        return this.http.get<DepartmentsResponse>(`${this.baseUrl}/departments`, { params });
    }

    createDepartment(data: Partial<Department>): Observable<Department> {
        return this.http.post<Department>(`${this.baseUrl}/departments`, data);
    }

    updateDepartment(id: string, data: Partial<Department>): Observable<Department> {
        return this.http.put<Department>(`${this.baseUrl}/departments/${id}`, { ...data, id });
    }

    deleteDepartment(id: string): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/departments/${id}`);
    }

    // Assets
    getAssets(pageNumber = 1, pageSize = 10, searchTerm?: string, categoryId?: string, departmentId?: string): Observable<AssetsResponse> {
        let params = new HttpParams().set('pageNumber', pageNumber).set('pageSize', pageSize);
        if (searchTerm) params = params.set('searchTerm', searchTerm);
        if (categoryId) params = params.set('categoryId', categoryId);
        if (departmentId) params = params.set('departmentId', departmentId);
        return this.http.get<AssetsResponse>(`${this.baseUrl}/assets`, { params });
    }

    getAssetById(id: string): Observable<Asset> {
        return this.http.get<Asset>(`${this.baseUrl}/assets/${id}`);
    }

    createAsset(data: Partial<Asset>): Observable<Asset> {
        return this.http.post<Asset>(`${this.baseUrl}/assets`, data);
    }

    updateAsset(id: string, data: Partial<Asset>): Observable<Asset> {
        return this.http.put<Asset>(`${this.baseUrl}/assets/${id}`, { ...data, id });
    }

    deleteAsset(id: string): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/assets/${id}`);
    }

    // Warranty
    getWarrantyClaims(pageNumber = 1, pageSize = 10, searchTerm?: string, assetId?: string): Observable<WarrantyClaimsResponse> {
        let params = new HttpParams().set('pageNumber', pageNumber).set('pageSize', pageSize);
        if (searchTerm) params = params.set('searchTerm', searchTerm);
        if (assetId) params = params.set('assetId', assetId);
        return this.http.get<WarrantyClaimsResponse>(`${this.baseUrl}/warranty`, { params });
    }

    createWarrantyClaim(data: { assetId: string; issueDescription: string; serviceProvider?: string; notes?: string }): Observable<WarrantyClaim> {
        return this.http.post<WarrantyClaim>(`${this.baseUrl}/warranty`, data);
    }

    updateWarrantyClaim(id: string, data: Partial<WarrantyClaim>): Observable<WarrantyClaim> {
        return this.http.put<WarrantyClaim>(`${this.baseUrl}/warranty/${id}`, { ...data, id });
    }

    getExpiringWarranty(days = 30, pageNumber = 1, pageSize = 10): Observable<any> {
        const params = new HttpParams()
            .set('daysUntilExpiry', days)
            .set('pageNumber', pageNumber)
            .set('pageSize', pageSize);
        return this.http.get(`${this.baseUrl}/warranty/expiring`, { params });
    }

    // Reports
    getDashboard(): Observable<AssetDashboard> {
        return this.http.get<AssetDashboard>(`${this.baseUrl}/reports/dashboard`);
    }

    getDepreciationReport(categoryId?: string, departmentId?: string): Observable<any[]> {
        let params = new HttpParams();
        if (categoryId) params = params.set('categoryId', categoryId);
        if (departmentId) params = params.set('departmentId', departmentId);
        return this.http.get<any[]>(`${this.baseUrl}/reports/depreciation`, { params });
    }

    getValueByCategory(): Observable<any[]> {
        return this.http.get<any[]>(`${this.baseUrl}/reports/value-by-category`);
    }

    getValueByDepartment(): Observable<any[]> {
        return this.http.get<any[]>(`${this.baseUrl}/reports/value-by-department`);
    }

    // Excel
    exportAssets(categoryId?: string, departmentId?: string): Observable<Blob> {
        let params = new HttpParams();
        if (categoryId) params = params.set('categoryId', categoryId);
        if (departmentId) params = params.set('departmentId', departmentId);
        return this.http.get(`${this.baseUrl}/excel/export`, { params, responseType: 'blob' });
    }

    getImportTemplate(): Observable<Blob> {
        return this.http.get(`${this.baseUrl}/excel/template`, { responseType: 'blob' });
    }

    importAssets(file: File, validateOnly = false): Observable<any> {
        const formData = new FormData();
        formData.append('file', file);
        formData.append('validateOnly', validateOnly.toString());
        return this.http.post(`${this.baseUrl}/excel/import`, formData);
    }

    // Barcode
    getQRCode(assetId: string, size = 10): Observable<Blob> {
        return this.http.get(`${this.baseUrl}/barcode/qr/${assetId}`, {
            params: new HttpParams().set('size', size),
            responseType: 'blob'
        });
    }

    getBarcode(assetId: string, size = 8): Observable<Blob> {
        return this.http.get(`${this.baseUrl}/barcode/barcode/${assetId}`, {
            params: new HttpParams().set('size', size),
            responseType: 'blob'
        });
    }

    lookupByCode(code: string): Observable<any> {
        return this.http.get(`${this.baseUrl}/barcode/lookup/${encodeURIComponent(code)}`);
    }
}
