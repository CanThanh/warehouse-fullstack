// User interfaces
export interface User {
    id: string;
    email: string;
    firstName: string;
    lastName: string;
    phoneNumber?: string;
    isActive: boolean;
    emailConfirmed?: boolean;
    lastLoginAt?: Date;
    createdAt: Date;
    updatedAt?: Date;
    roles?: string[];
}



// Auth interfaces
export interface LoginRequest {
    email: string;
    password: string;
}

export interface LoginResponse {
    userId: string;
    email: string;
    firstName: string;
    lastName: string;
    accessToken: string;
    refreshToken: string;
    expiresAt: Date;
}

export interface RegisterRequest {
    email: string;
    password: string;
    firstName: string;
    lastName: string;
}

export interface RegisterResponse {
    userId: string;
    email: string;
}

export interface RefreshTokenRequest {
    refreshToken: string;
}

export interface RefreshTokenResponse {
    accessToken: string;
    refreshToken: string;
    expiresAt: Date;
}

// Role interfaces
export interface Role {
    id: string;
    name: string;
    description?: string;
    isSystemRole: boolean;
    createdAt: Date;
    updatedAt?: Date;
}

// Group interfaces
export interface Group {
    id: string;
    name: string;
    description?: string;
    createdAt: Date;
    updatedAt?: Date;
}

// Menu interfaces
export interface Menu {
    id: string;
    name: string;
    displayName?: string;
    icon?: string;
    route?: string;
    path?: string;
    parentId?: string;
    order: number;
    isActive: boolean;
    createdAt: Date;
    updatedAt?: Date;
    children?: Menu[];
}

// Warehouse interfaces
export interface Warehouse {
    id: string;
    name: string;
    location?: string;
    description?: string;
    isActive: boolean;
    createdAt: Date;
    updatedAt?: Date;
}

export interface Category {
    id: string;
    name: string;
    description?: string;
    parentId?: string;
    isActive: boolean;
    createdAt: Date;
    updatedAt?: Date;
}

export interface Product {
    id: string;
    sku: string;
    name: string;
    description?: string;
    categoryId: string;
    categoryName?: string;
    unitPrice: number;
    unit?: string;
    barcode?: string;
    isActive: boolean;
    createdAt: Date;
    updatedAt?: Date;
}

export interface Inventory {
    id: string;
    warehouseId: string;
    warehouseName?: string;
    productId: string;
    productName?: string;
    productSku?: string;
    quantity: number;
    minQuantity: number;
    maxQuantity: number;
}

export interface InventoryTransaction {
    id: string;
    productId: string;
    productName?: string;
    warehouseId: string;
    warehouseName?: string;
    destinationWarehouseId?: string;
    destinationWarehouseName?: string;
    type: 'StockIn' | 'StockOut' | 'Transfer' | 'Adjustment';
    quantity: number;
    quantityBefore: number;
    quantityAfter: number;
    referenceNumber?: string;
    notes?: string;
    createdAt: Date;
}

// API Response interfaces
export interface PaginatedResponse<T> {
    items: T[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
}

export interface GetUsersResponse {
    users: User[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
}

export interface GetProductsResponse {
    products: Product[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
}

export interface GetInventoryResponse {
    inventories: Inventory[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
}

export interface GetRolesResponse {
    roles: Role[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
}

export interface GetGroupsResponse {
    groups: Group[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
}

export interface GetMenusResponse {
    menus: Menu[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
}

export interface GetWarehousesResponse {
    warehouses: Warehouse[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
}

export interface GetCategoriesResponse {
    categories: Category[];
    totalCount: number;
    pageNumber: number;
    pageSize: number;
    totalPages: number;
}

// ============================================
// Save Request interfaces (for create/update)
// ============================================

export interface SaveRoleRequest {
    name: string;
    description?: string;
}

export interface SaveGroupRequest {
    name: string;
    description?: string;
}

export interface SaveUserRequest {
    email?: string;
    password?: string;
    firstName: string;
    lastName: string;
    phoneNumber?: string;
    isActive?: boolean;
}

export interface SaveMenuRequest {
    name: string;
    displayName?: string;
    icon?: string;
    route?: string;
    parentId?: string;
    order: number;
    isActive: boolean;
}

export interface SaveWarehouseRequest {
    name: string;
    location?: string;
    description?: string;
    isActive: boolean;
}

export interface SaveProductRequest {
    sku: string;
    name: string;
    description?: string;
    categoryId: string;
    unitPrice: number;
    unit?: string;
    barcode?: string;
    isActive: boolean;
}

export interface SaveCategoryRequest {
    name: string;
    description?: string;
    parentId?: string;
    isActive: boolean;
}

// Stock operation requests
export interface StockInRequest {
    warehouseId: string;
    productId: string;
    quantity: number;
    notes?: string;
}

export interface StockOutRequest {
    warehouseId: string;
    productId: string;
    quantity: number;
    notes?: string;
}

export interface TransferRequest {
    sourceWarehouseId: string;
    destinationWarehouseId: string;
    productId: string;
    quantity: number;
    notes?: string;
}

// Permission DTOs
export interface UserPermissionDto {
    menuName: string;
    menuRoute?: string;
    menuIcon?: string;
    parentId?: string;
    order: number;
    canView: boolean;
    canCreate: boolean;
    canEdit: boolean;
    canDelete: boolean;
    canExport: boolean;
    canImport: boolean;
}

// Junction table DTOs
export interface UserRoleDto {
    userId: string;
    roleId: string;
    roleName: string;
    assignedAt: Date;
}

export interface UserGroupDto {
    userId: string;
    groupId: string;
    groupName: string;
    assignedAt: Date;
}

export interface GroupRoleDto {
    groupId: string;
    roleId: string;
    roleName: string;
    assignedAt: Date;
}

export interface RoleMenuPermissionDto {
    roleId: string;
    menuId: string;
    menuName: string;
    canView: boolean;
    canCreate: boolean;
    canEdit: boolean;
    canDelete: boolean;
    canExport: boolean;
    canImport: boolean;
}
