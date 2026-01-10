-- ============================================
-- Fullstack Boilerplate Database Schema
-- Database: MySQL 8.0+
-- ============================================

-- Create database
CREATE DATABASE IF NOT EXISTS FullstackBoilerplate
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE FullstackBoilerplate;

-- ============================================
-- IDENTITY MODULE
-- ============================================

-- Users table
CREATE TABLE Users (
    Id CHAR(36) PRIMARY KEY,
    Email VARCHAR(256) NOT NULL UNIQUE,
    PasswordHash VARCHAR(500) NOT NULL,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    PhoneNumber VARCHAR(20),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    EmailConfirmed BOOLEAN NOT NULL DEFAULT FALSE,
    LastLoginAt DATETIME(6),
    PasswordResetToken VARCHAR(500),
    PasswordResetTokenExpiry DATETIME(6),
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    IsDeleted BOOLEAN NOT NULL DEFAULT FALSE,
    DeletedAt DATETIME(6),
    DeletedBy VARCHAR(256),
    INDEX idx_email (Email),
    INDEX idx_isdeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- UserTokens table
CREATE TABLE UserTokens (
    Id CHAR(36) PRIMARY KEY,
    UserId CHAR(36) NOT NULL,
    RefreshToken VARCHAR(500) NOT NULL,
    ExpiresAt DATETIME(6) NOT NULL,
    IsRevoked BOOLEAN NOT NULL DEFAULT FALSE,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    IpAddress VARCHAR(50),
    UserAgent VARCHAR(500),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    INDEX idx_refreshtoken (RefreshToken),
    INDEX idx_userid (UserId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- AUTHORIZATION MODULE
-- ============================================

-- Roles table
CREATE TABLE Roles (
    Id CHAR(36) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL UNIQUE,
    Description VARCHAR(500),
    IsSystemRole BOOLEAN NOT NULL DEFAULT FALSE,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    IsDeleted BOOLEAN NOT NULL DEFAULT FALSE,
    DeletedAt DATETIME(6),
    DeletedBy VARCHAR(256),
    INDEX idx_name (Name),
    INDEX idx_isdeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Groups table
CREATE TABLE `Groups` (
    Id CHAR(36) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL UNIQUE,
    Description VARCHAR(500),
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    IsDeleted BOOLEAN NOT NULL DEFAULT FALSE,
    DeletedAt DATETIME(6),
    DeletedBy VARCHAR(256),
    INDEX idx_name (Name),
    INDEX idx_isdeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Menus table (tree structure)
CREATE TABLE Menus (
    Id CHAR(36) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    DisplayName VARCHAR(100),
    Icon VARCHAR(50),
    Route VARCHAR(500),
    `Order` INT NOT NULL DEFAULT 0,
    ParentId CHAR(36),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    IsDeleted BOOLEAN NOT NULL DEFAULT FALSE,
    DeletedAt DATETIME(6),
    DeletedBy VARCHAR(256),
    FOREIGN KEY (ParentId) REFERENCES Menus(Id) ON DELETE RESTRICT,
    INDEX idx_parentid (ParentId),
    INDEX idx_isactive (IsActive),
    INDEX idx_isdeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- RoleMenuPermissions table (granular permissions)
CREATE TABLE RoleMenuPermissions (
    Id CHAR(36) PRIMARY KEY,
    RoleId CHAR(36) NOT NULL,
    MenuId CHAR(36) NOT NULL,
    CanView BOOLEAN NOT NULL DEFAULT FALSE,
    CanCreate BOOLEAN NOT NULL DEFAULT FALSE,
    CanEdit BOOLEAN NOT NULL DEFAULT FALSE,
    CanDelete BOOLEAN NOT NULL DEFAULT FALSE,
    CanExport BOOLEAN NOT NULL DEFAULT FALSE,
    CanImport BOOLEAN NOT NULL DEFAULT FALSE,
    FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE,
    FOREIGN KEY (MenuId) REFERENCES Menus(Id) ON DELETE CASCADE,
    UNIQUE KEY uk_role_menu (RoleId, MenuId),
    INDEX idx_roleid (RoleId),
    INDEX idx_menuid (MenuId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- UserRoles table
CREATE TABLE UserRoles (
    Id CHAR(36) PRIMARY KEY,
    UserId CHAR(36) NOT NULL,
    RoleId CHAR(36) NOT NULL,
    AssignedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    AssignedBy VARCHAR(256),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE,
    UNIQUE KEY uk_user_role (UserId, RoleId),
    INDEX idx_userid (UserId),
    INDEX idx_roleid (RoleId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- UserGroups table
CREATE TABLE UserGroups (
    Id CHAR(36) PRIMARY KEY,
    UserId CHAR(36) NOT NULL,
    GroupId CHAR(36) NOT NULL,
    AssignedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    AssignedBy VARCHAR(256),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (GroupId) REFERENCES `Groups`(Id) ON DELETE CASCADE,
    UNIQUE KEY uk_user_group (UserId, GroupId),
    INDEX idx_userid (UserId),
    INDEX idx_groupid (GroupId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- GroupRoles table
CREATE TABLE GroupRoles (
    Id CHAR(36) PRIMARY KEY,
    GroupId CHAR(36) NOT NULL,
    RoleId CHAR(36) NOT NULL,
    AssignedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    AssignedBy VARCHAR(256),
    FOREIGN KEY (GroupId) REFERENCES `Groups`(Id) ON DELETE CASCADE,
    FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE,
    UNIQUE KEY uk_group_role (GroupId, RoleId),
    INDEX idx_groupid (GroupId),
    INDEX idx_roleid (RoleId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- WAREHOUSE MODULE
-- ============================================

-- Warehouses table
CREATE TABLE Warehouses (
    Id CHAR(36) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL UNIQUE,
    Location VARCHAR(500),
    Description VARCHAR(500),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    IsDeleted BOOLEAN NOT NULL DEFAULT FALSE,
    DeletedAt DATETIME(6),
    DeletedBy VARCHAR(256),
    INDEX idx_name (Name),
    INDEX idx_isdeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ProductCategories table (tree structure)
CREATE TABLE ProductCategories (
    Id CHAR(36) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL UNIQUE,
    Description VARCHAR(500),
    ParentId CHAR(36),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    IsDeleted BOOLEAN NOT NULL DEFAULT FALSE,
    DeletedAt DATETIME(6),
    DeletedBy VARCHAR(256),
    FOREIGN KEY (ParentId) REFERENCES ProductCategories(Id) ON DELETE RESTRICT,
    INDEX idx_parentid (ParentId),
    INDEX idx_isdeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Products table
CREATE TABLE Products (
    Id CHAR(36) PRIMARY KEY,
    SKU VARCHAR(50) NOT NULL UNIQUE,
    Name VARCHAR(200) NOT NULL,
    Description VARCHAR(1000),
    CategoryId CHAR(36) NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0,
    Unit VARCHAR(20),
    Barcode VARCHAR(50),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    IsDeleted BOOLEAN NOT NULL DEFAULT FALSE,
    DeletedAt DATETIME(6),
    DeletedBy VARCHAR(256),
    FOREIGN KEY (CategoryId) REFERENCES ProductCategories(Id) ON DELETE RESTRICT,
    INDEX idx_sku (SKU),
    INDEX idx_categoryid (CategoryId),
    INDEX idx_isdeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Inventories table
CREATE TABLE Inventories (
    Id CHAR(36) PRIMARY KEY,
    WarehouseId CHAR(36) NOT NULL,
    ProductId CHAR(36) NOT NULL,
    Quantity DECIMAL(18,4) NOT NULL DEFAULT 0,
    MinQuantity DECIMAL(18,4) NOT NULL DEFAULT 0,
    MaxQuantity DECIMAL(18,4) NOT NULL DEFAULT 0,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    FOREIGN KEY (WarehouseId) REFERENCES Warehouses(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE,
    UNIQUE KEY uk_warehouse_product (WarehouseId, ProductId),
    INDEX idx_warehouseid (WarehouseId),
    INDEX idx_productid (ProductId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- InventoryTransactions table
CREATE TABLE InventoryTransactions (
    Id CHAR(36) PRIMARY KEY,
    ProductId CHAR(36) NOT NULL,
    WarehouseId CHAR(36) NOT NULL,
    DestinationWarehouseId CHAR(36),
    Type TINYINT NOT NULL COMMENT '1=StockIn, 2=StockOut, 3=Transfer, 4=Adjustment',
    Quantity DECIMAL(18,4) NOT NULL,
    QuantityBefore DECIMAL(18,4) NOT NULL,
    QuantityAfter DECIMAL(18,4) NOT NULL,
    ReferenceNumber VARCHAR(50),
    Notes VARCHAR(500),
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE,
    FOREIGN KEY (WarehouseId) REFERENCES Warehouses(Id) ON DELETE CASCADE,
    FOREIGN KEY (DestinationWarehouseId) REFERENCES Warehouses(Id) ON DELETE RESTRICT,
    INDEX idx_productid (ProductId),
    INDEX idx_warehouseid (WarehouseId),
    INDEX idx_createdat (CreatedAt)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- ASSET MODULE
-- ============================================

-- AssetCategories table (tree structure)
CREATE TABLE AssetCategories (
    Id CHAR(36) PRIMARY KEY,
    Code VARCHAR(50) NOT NULL UNIQUE,
    Name VARCHAR(100) NOT NULL,
    Description VARCHAR(500),
    ParentId CHAR(36),
    DefaultUsefulLifeMonths INT NOT NULL DEFAULT 60,
    DefaultDepreciationMethod TINYINT NOT NULL DEFAULT 1 COMMENT '1=StraightLine, 2=DecliningBalance, 3=SumOfYearsDigits',
    DepreciationRate DECIMAL(5,2) NOT NULL DEFAULT 0,
    DisplayOrder INT NOT NULL DEFAULT 0,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    IsDeleted BOOLEAN NOT NULL DEFAULT FALSE,
    DeletedAt DATETIME(6),
    DeletedBy VARCHAR(256),
    FOREIGN KEY (ParentId) REFERENCES AssetCategories(Id) ON DELETE RESTRICT,
    INDEX idx_code (Code),
    INDEX idx_parentid (ParentId),
    INDEX idx_isdeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Departments table (tree structure)
CREATE TABLE Departments (
    Id CHAR(36) PRIMARY KEY,
    Code VARCHAR(50) NOT NULL UNIQUE,
    Name VARCHAR(100) NOT NULL,
    Description VARCHAR(500),
    ParentId CHAR(36),
    Address VARCHAR(500),
    PhoneNumber VARCHAR(20),
    Email VARCHAR(256),
    ManagerName VARCHAR(100),
    DisplayOrder INT NOT NULL DEFAULT 0,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    IsDeleted BOOLEAN NOT NULL DEFAULT FALSE,
    DeletedAt DATETIME(6),
    DeletedBy VARCHAR(256),
    FOREIGN KEY (ParentId) REFERENCES Departments(Id) ON DELETE RESTRICT,
    INDEX idx_code (Code),
    INDEX idx_parentid (ParentId),
    INDEX idx_isdeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Assets table (main asset table)
CREATE TABLE Assets (
    Id CHAR(36) PRIMARY KEY,
    Code VARCHAR(50) NOT NULL UNIQUE,
    Name VARCHAR(200) NOT NULL,
    Description VARCHAR(1000),
    CategoryId CHAR(36) NOT NULL,
    DepartmentId CHAR(36) NOT NULL,
    OriginalValue DECIMAL(18,2) NOT NULL DEFAULT 0,
    CurrentValue DECIMAL(18,2) NOT NULL DEFAULT 0,
    AccumulatedDepreciation DECIMAL(18,2) NOT NULL DEFAULT 0,
    AcquisitionDate DATE NOT NULL,
    UsageStartDate DATE,
    DepreciationEndDate DATE,
    SerialNumber VARCHAR(100),
    Model VARCHAR(100),
    Manufacturer VARCHAR(100),
    Supplier VARCHAR(200),
    InvoiceNumber VARCHAR(50),
    InvoiceDate DATE,
    Location VARCHAR(500),
    Status TINYINT NOT NULL DEFAULT 1 COMMENT '1=Active, 2=UnderMaintenance, 3=Disposed, 4=Lost, 5=Pending',
    UsefulLifeMonths INT NOT NULL DEFAULT 60,
    DepreciationMethod TINYINT NOT NULL DEFAULT 1 COMMENT '1=StraightLine, 2=DecliningBalance, 3=SumOfYearsDigits',
    DepreciationRate DECIMAL(5,2) NOT NULL DEFAULT 0,
    Quantity INT NOT NULL DEFAULT 1,
    Unit VARCHAR(20),
    FundingSource VARCHAR(100),
    WarrantyMonths INT NOT NULL DEFAULT 0,
    WarrantyEndDate DATE,
    Barcode VARCHAR(100),
    ImageUrl VARCHAR(500),
    Notes VARCHAR(2000),
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    IsDeleted BOOLEAN NOT NULL DEFAULT FALSE,
    DeletedAt DATETIME(6),
    DeletedBy VARCHAR(256),
    FOREIGN KEY (CategoryId) REFERENCES AssetCategories(Id) ON DELETE RESTRICT,
    FOREIGN KEY (DepartmentId) REFERENCES Departments(Id) ON DELETE RESTRICT,
    INDEX idx_code (Code),
    INDEX idx_categoryid (CategoryId),
    INDEX idx_departmentid (DepartmentId),
    INDEX idx_status (Status),
    INDEX idx_barcode (Barcode),
    INDEX idx_isdeleted (IsDeleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AssetWarrantyClaims table (warranty management)
CREATE TABLE AssetWarrantyClaims (
    Id CHAR(36) PRIMARY KEY,
    AssetId CHAR(36) NOT NULL,
    ClaimNumber VARCHAR(50) NOT NULL,
    ClaimDate DATE NOT NULL,
    IssueDescription VARCHAR(2000) NOT NULL,
    Status TINYINT NOT NULL DEFAULT 1 COMMENT '1=Pending, 2=Approved, 3=InProgress, 4=Completed, 5=Rejected',
    Resolution VARCHAR(2000),
    ResolvedDate DATE,
    ServiceProvider VARCHAR(200),
    ContactPerson VARCHAR(100),
    ContactPhone VARCHAR(20),
    Cost DECIMAL(18,2) NOT NULL DEFAULT 0,
    Notes VARCHAR(2000),
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    UpdatedAt DATETIME(6),
    UpdatedBy VARCHAR(256),
    FOREIGN KEY (AssetId) REFERENCES Assets(Id) ON DELETE CASCADE,
    INDEX idx_assetid (AssetId),
    INDEX idx_claimnumber (ClaimNumber),
    INDEX idx_status (Status),
    INDEX idx_claimdate (ClaimDate)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AssetDepreciations table (depreciation history)
CREATE TABLE AssetDepreciations (
    Id CHAR(36) PRIMARY KEY,
    AssetId CHAR(36) NOT NULL,
    DepreciationDate DATE NOT NULL,
    Period VARCHAR(20) NOT NULL COMMENT 'e.g. 2024-01, 2024-Q1',
    BeginningValue DECIMAL(18,2) NOT NULL,
    DepreciationAmount DECIMAL(18,2) NOT NULL,
    EndingValue DECIMAL(18,2) NOT NULL,
    AccumulatedDepreciation DECIMAL(18,2) NOT NULL,
    Notes VARCHAR(500),
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    FOREIGN KEY (AssetId) REFERENCES Assets(Id) ON DELETE CASCADE,
    INDEX idx_assetid (AssetId),
    INDEX idx_depreciationdate (DepreciationDate),
    INDEX idx_period (Period)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- AssetTransactions table (asset movement history)
CREATE TABLE AssetTransactions (
    Id CHAR(36) PRIMARY KEY,
    AssetId CHAR(36) NOT NULL,
    TransactionType TINYINT NOT NULL COMMENT '1=Acquisition, 2=Transfer, 3=Maintenance, 4=Disposal, 5=Revaluation, 6=Adjustment',
    TransactionDate DATE NOT NULL,
    ReferenceNumber VARCHAR(50),
    FromDepartmentId CHAR(36),
    ToDepartmentId CHAR(36),
    FromLocation VARCHAR(500),
    ToLocation VARCHAR(500),
    ValueBefore DECIMAL(18,2),
    ValueAfter DECIMAL(18,2),
    Reason VARCHAR(1000),
    Notes VARCHAR(2000),
    AttachmentUrl VARCHAR(500),
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    CreatedBy VARCHAR(256),
    FOREIGN KEY (AssetId) REFERENCES Assets(Id) ON DELETE CASCADE,
    FOREIGN KEY (FromDepartmentId) REFERENCES Departments(Id) ON DELETE RESTRICT,
    FOREIGN KEY (ToDepartmentId) REFERENCES Departments(Id) ON DELETE RESTRICT,
    INDEX idx_assetid (AssetId),
    INDEX idx_transactiontype (TransactionType),
    INDEX idx_transactiondate (TransactionDate)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- SEED DATA
-- ============================================


-- Insert default roles
INSERT INTO Roles (Id, Name, Description, IsSystemRole, CreatedAt) VALUES
(UUID(), 'SuperAdmin', 'Super Administrator with full access', TRUE, NOW(6)),
(UUID(), 'Admin', 'Administrator with management access', TRUE, NOW(6)),
(UUID(), 'Manager', 'Manager with moderate access', FALSE, NOW(6)),
(UUID(), 'User', 'Regular user with limited access', TRUE, NOW(6)),
(UUID(), 'Viewer', 'Read-only user', FALSE, NOW(6));

-- Insert test groups
INSERT INTO `Groups` (Id, Name, Description, CreatedAt) VALUES
(UUID(), 'Developers', 'Development team members', NOW(6)),
(UUID(), 'Managers', 'Management team', NOW(6)),
(UUID(), 'Viewers', 'Read-only users', NOW(6)),
(UUID(), 'Support', 'Customer support team', NOW(6));

-- Insert hierarchical menu structure
SET @dashboardId = UUID();
SET @administrationId = UUID();
SET @usersId = UUID();
SET @rolesId = UUID();
SET @groupsId = UUID();
SET @menusId = UUID();
SET @reportsId = UUID();
SET @userReportsId = UUID();
SET @activityReportsId = UUID();
SET @settingsId = UUID();
SET @profileId = UUID();
SET @securityId = UUID();

-- Root level menus
INSERT INTO Menus (Id, Name, DisplayName, Icon, Route, `Order`, ParentId, IsActive, CreatedAt) VALUES
(@dashboardId, 'dashboard', 'Dashboard', 'dashboard', '/dashboard', 1, NULL, TRUE, NOW(6)),
(@administrationId, 'administration', 'Administration', 'settings', NULL, 2, NULL, TRUE, NOW(6)),
(@reportsId, 'reports', 'Reports', 'bar_chart', NULL, 3, NULL, TRUE, NOW(6)),
(@settingsId, 'settings', 'Settings', 'settings', NULL, 4, NULL, TRUE, NOW(6));

-- Administration submenus
INSERT INTO Menus (Id, Name, DisplayName, Icon, Route, `Order`, ParentId, IsActive, CreatedAt) VALUES
(@usersId, 'users', 'User Management', 'people', '/administration/users', 1, @administrationId, TRUE, NOW(6)),
(@rolesId, 'roles', 'Role Management', 'shield', '/administration/roles', 2, @administrationId, TRUE, NOW(6)),
(@groupsId, 'groups', 'Group Management', 'group', '/administration/groups', 3, @administrationId, TRUE, NOW(6)),
(@menusId, 'menus', 'Menu Management', 'menu', '/administration/menus', 4, @administrationId, TRUE, NOW(6));

-- Reports submenus
INSERT INTO Menus (Id, Name, DisplayName, Icon, Route, `Order`, ParentId, IsActive, CreatedAt) VALUES
(@userReportsId, 'user-reports', 'User Reports', 'people_outline', '/reports/users', 1, @reportsId, TRUE, NOW(6)),
(@activityReportsId, 'activity-reports', 'Activity Reports', 'timeline', '/reports/activity', 2, @reportsId, TRUE, NOW(6));

-- Settings submenus
INSERT INTO Menus (Id, Name, DisplayName, Icon, Route, `Order`, ParentId, IsActive, CreatedAt) VALUES
(@profileId, 'profile', 'Profile', 'person', '/settings/profile', 1, @settingsId, TRUE, NOW(6)),
(@securityId, 'security', 'Security', 'lock', '/settings/security', 2, @settingsId, TRUE, NOW(6));

-- Grant SuperAdmin full permissions on all menus
INSERT INTO RoleMenuPermissions (Id, RoleId, MenuId, CanView, CanCreate, CanEdit, CanDelete, CanExport, CanImport)
SELECT 
    UUID(),
    (SELECT Id FROM Roles WHERE Name = 'SuperAdmin'),
    m.Id,
    TRUE, TRUE, TRUE, TRUE, TRUE, TRUE
FROM Menus m;

-- Grant Admin permissions (all except delete on critical menus)
INSERT INTO RoleMenuPermissions (Id, RoleId, MenuId, CanView, CanCreate, CanEdit, CanDelete, CanExport, CanImport)
SELECT 
    UUID(),
    (SELECT Id FROM Roles WHERE Name = 'Admin'),
    m.Id,
    TRUE, TRUE, TRUE, 
    CASE WHEN m.Name IN ('users', 'roles', 'groups') THEN FALSE ELSE TRUE END,
    TRUE, FALSE
FROM Menus m;

-- Grant Manager permissions (view and edit on most, create on some)
INSERT INTO RoleMenuPermissions (Id, RoleId, MenuId, CanView, CanCreate, CanEdit, CanDelete, CanExport, CanImport)
SELECT 
    UUID(),
    (SELECT Id FROM Roles WHERE Name = 'Manager'),
    m.Id,
    TRUE,
    CASE WHEN m.Name IN ('dashboard', 'reports', 'user-reports', 'activity-reports', 'profile', 'security') THEN TRUE ELSE FALSE END,
    CASE WHEN m.Name IN ('dashboard', 'reports', 'user-reports', 'activity-reports', 'profile', 'security') THEN TRUE ELSE FALSE END,
    FALSE,
    TRUE,
    FALSE
FROM Menus m
WHERE m.Name NOT IN ('administration', 'users', 'roles', 'groups', 'menus');

-- Grant User permissions (view dashboard, reports, and settings)
INSERT INTO RoleMenuPermissions (Id, RoleId, MenuId, CanView, CanCreate, CanEdit, CanDelete, CanExport, CanImport)
SELECT 
    UUID(),
    (SELECT Id FROM Roles WHERE Name = 'User'),
    m.Id,
    TRUE,
    CASE WHEN m.Name IN ('profile') THEN TRUE ELSE FALSE END,
    CASE WHEN m.Name IN ('profile', 'security') THEN TRUE ELSE FALSE END,
    FALSE, FALSE, FALSE
FROM Menus m
WHERE m.Name IN ('dashboard', 'reports', 'user-reports', 'activity-reports', 'settings', 'profile', 'security');

-- Grant Viewer read-only permissions
INSERT INTO RoleMenuPermissions (Id, RoleId, MenuId, CanView, CanCreate, CanEdit, CanDelete, CanExport, CanImport)
SELECT 
    UUID(),
    (SELECT Id FROM Roles WHERE Name = 'Viewer'),
    m.Id,
    TRUE, FALSE, FALSE, FALSE, FALSE, FALSE
FROM Menus m
WHERE m.Name IN ('dashboard', 'reports', 'user-reports', 'activity-reports', 'profile');

-- Insert test users
-- Password for all test users: "Password123!" (hashed with BCrypt)
-- Hash: NhTsf8rBxwoJrhfxUVFDdFKLieYgCudL8OjU7nF0oGvyHAfBWrCCpIKCwM6N5N4S (example hash)
SET @superAdminUserId = UUID();
SET @adminUserId = UUID();
SET @managerUserId = UUID();
SET @userUserId = UUID();
SET @viewerUserId = UUID();
SET @devUserId = UUID();

INSERT INTO Users (Id, Email, PasswordHash, FirstName, LastName, PhoneNumber, IsActive, EmailConfirmed, CreatedAt) VALUES
(@superAdminUserId, 'superadmin@test.com', 'NhTsf8rBxwoJrhfxUVFDdFKLieYgCudL8OjU7nF0oGvyHAfBWrCCpIKCwM6N5N4S', 'Super', 'Admin', '+84901234567', TRUE, TRUE, NOW(6)),
(@adminUserId, 'admin@test.com', 'NhTsf8rBxwoJrhfxUVFDdFKLieYgCudL8OjU7nF0oGvyHAfBWrCCpIKCwM6N5N4S', 'John', 'Admin', '+84901234568', TRUE, TRUE, NOW(6)),
(@managerUserId, 'manager@test.com', 'NhTsf8rBxwoJrhfxUVFDdFKLieYgCudL8OjU7nF0oGvyHAfBWrCCpIKCwM6N5N4S', 'Jane', 'Manager', '+84901234569', TRUE, TRUE, NOW(6)),
(@userUserId, 'user@test.com', 'NhTsf8rBxwoJrhfxUVFDdFKLieYgCudL8OjU7nF0oGvyHAfBWrCCpIKCwM6N5N4S', 'Bob', 'User', '+84901234570', TRUE, TRUE, NOW(6)),
(@viewerUserId, 'viewer@test.com', 'NhTsf8rBxwoJrhfxUVFDdFKLieYgCudL8OjU7nF0oGvyHAfBWrCCpIKCwM6N5N4S', 'Alice', 'Viewer', '+84901234571', TRUE, TRUE, NOW(6)),
(@devUserId, 'developer@test.com', 'NhTsf8rBxwoJrhfxUVFDdFKLieYgCudL8OjU7nF0oGvyHAfBWrCCpIKCwM6N5N4S', 'Charlie', 'Developer', '+84901234572', TRUE, TRUE, NOW(6));

-- Assign roles to users
INSERT INTO UserRoles (Id, UserId, RoleId, AssignedAt, AssignedBy) VALUES
(UUID(), @superAdminUserId, (SELECT Id FROM Roles WHERE Name = 'SuperAdmin'), NOW(6), 'System'),
(UUID(), @adminUserId, (SELECT Id FROM Roles WHERE Name = 'Admin'), NOW(6), 'System'),
(UUID(), @managerUserId, (SELECT Id FROM Roles WHERE Name = 'Manager'), NOW(6), 'System'),
(UUID(), @userUserId, (SELECT Id FROM Roles WHERE Name = 'User'), NOW(6), 'System'),
(UUID(), @viewerUserId, (SELECT Id FROM Roles WHERE Name = 'Viewer'), NOW(6), 'System'),
(UUID(), @devUserId, (SELECT Id FROM Roles WHERE Name = 'User'), NOW(6), 'System');

-- Assign users to groups
INSERT INTO UserGroups (Id, UserId, GroupId, AssignedAt, AssignedBy) VALUES
(UUID(), @devUserId, (SELECT Id FROM `Groups` WHERE Name = 'Developers'), NOW(6), 'System'),
(UUID(), @managerUserId, (SELECT Id FROM `Groups` WHERE Name = 'Managers'), NOW(6), 'System'),
(UUID(), @viewerUserId, (SELECT Id FROM `Groups` WHERE Name = 'Viewers'), NOW(6), 'System'),
(UUID(), @adminUserId, (SELECT Id FROM `Groups` WHERE Name = 'Managers'), NOW(6), 'System');

-- Assign roles to groups
INSERT INTO GroupRoles (Id, GroupId, RoleId, AssignedAt, AssignedBy) VALUES
(UUID(), (SELECT Id FROM `Groups` WHERE Name = 'Developers'), (SELECT Id FROM Roles WHERE Name = 'User'), NOW(6), 'System'),
(UUID(), (SELECT Id FROM `Groups` WHERE Name = 'Managers'), (SELECT Id FROM Roles WHERE Name = 'Manager'), NOW(6), 'System'),
(UUID(), (SELECT Id FROM `Groups` WHERE Name = 'Viewers'), (SELECT Id FROM Roles WHERE Name = 'Viewer'), NOW(6), 'System');

-- ============================================
-- WAREHOUSE SEED DATA
-- ============================================

-- Insert test warehouses
SET @warehouse1Id = UUID();
SET @warehouse2Id = UUID();
SET @warehouse3Id = UUID();

INSERT INTO Warehouses (Id, Name, Location, Description, IsActive, CreatedAt) VALUES
(@warehouse1Id, 'Main Warehouse', 'Ho Chi Minh City', 'Primary warehouse for all products', TRUE, NOW(6)),
(@warehouse2Id, 'North Warehouse', 'Hanoi', 'Northern region distribution center', TRUE, NOW(6)),
(@warehouse3Id, 'Central Warehouse', 'Da Nang', 'Central region storage facility', TRUE, NOW(6));

-- Insert test categories
SET @electronicsId = UUID();
SET @clothingId = UUID();
SET @foodId = UUID();
SET @phonesCatId = UUID();
SET @laptopsCatId = UUID();

INSERT INTO ProductCategories (Id, Name, Description, ParentId, IsActive, CreatedAt) VALUES
(@electronicsId, 'Electronics', 'Electronic devices and gadgets', NULL, TRUE, NOW(6)),
(@clothingId, 'Clothing', 'Apparel and fashion items', NULL, TRUE, NOW(6)),
(@foodId, 'Food & Beverages', 'Food products and drinks', NULL, TRUE, NOW(6)),
(@phonesCatId, 'Mobile Phones', 'Smartphones and accessories', @electronicsId, TRUE, NOW(6)),
(@laptopsCatId, 'Laptops', 'Notebook computers', @electronicsId, TRUE, NOW(6));

-- Insert test products
SET @product1Id = UUID();
SET @product2Id = UUID();
SET @product3Id = UUID();
SET @product4Id = UUID();
SET @product5Id = UUID();

INSERT INTO Products (Id, SKU, Name, Description, CategoryId, UnitPrice, Unit, Barcode, IsActive, CreatedAt) VALUES
(@product1Id, 'PHONE-001', 'iPhone 15 Pro', 'Apple iPhone 15 Pro 256GB', @phonesCatId, 1199.00, 'pcs', '1234567890123', TRUE, NOW(6)),
(@product2Id, 'PHONE-002', 'Samsung Galaxy S24', 'Samsung Galaxy S24 Ultra 512GB', @phonesCatId, 1099.00, 'pcs', '1234567890124', TRUE, NOW(6)),
(@product3Id, 'LAPTOP-001', 'MacBook Pro 14', 'Apple MacBook Pro 14 M3 Pro', @laptopsCatId, 1999.00, 'pcs', '1234567890125', TRUE, NOW(6)),
(@product4Id, 'LAPTOP-002', 'ThinkPad X1 Carbon', 'Lenovo ThinkPad X1 Carbon Gen 11', @laptopsCatId, 1549.00, 'pcs', '1234567890126', TRUE, NOW(6)),
(@product5Id, 'SHIRT-001', 'Cotton T-Shirt', 'Premium cotton t-shirt', @clothingId, 29.99, 'pcs', '1234567890127', TRUE, NOW(6));

-- Insert test inventory
INSERT INTO Inventories (Id, WarehouseId, ProductId, Quantity, MinQuantity, MaxQuantity, CreatedAt) VALUES
(UUID(), @warehouse1Id, @product1Id, 100.0000, 10.0000, 500.0000, NOW(6)),
(UUID(), @warehouse1Id, @product2Id, 150.0000, 15.0000, 600.0000, NOW(6)),
(UUID(), @warehouse1Id, @product3Id, 50.0000, 5.0000, 200.0000, NOW(6)),
(UUID(), @warehouse2Id, @product1Id, 75.0000, 10.0000, 300.0000, NOW(6)),
(UUID(), @warehouse2Id, @product4Id, 40.0000, 5.0000, 150.0000, NOW(6)),
(UUID(), @warehouse3Id, @product5Id, 500.0000, 50.0000, 2000.0000, NOW(6));

-- Insert sample inventory transactions (StockIn)
INSERT INTO InventoryTransactions (Id, ProductId, WarehouseId, DestinationWarehouseId, Type, Quantity, QuantityBefore, QuantityAfter, ReferenceNumber, Notes, CreatedAt) VALUES
(UUID(), @product1Id, @warehouse1Id, NULL, 1, 100.0000, 0.0000, 100.0000, 'PO-2024-001', 'Initial stock purchase', NOW(6)),
(UUID(), @product2Id, @warehouse1Id, NULL, 1, 150.0000, 0.0000, 150.0000, 'PO-2024-002', 'Initial stock purchase', NOW(6)),
(UUID(), @product3Id, @warehouse1Id, NULL, 1, 50.0000, 0.0000, 50.0000, 'PO-2024-003', 'Initial stock purchase', NOW(6));

-- ============================================
-- ASSET SEED DATA
-- ============================================

-- Insert asset categories
SET @assetCat1Id = UUID();
SET @assetCat2Id = UUID();
SET @assetCat3Id = UUID();
SET @assetCat4Id = UUID();
SET @assetCat5Id = UUID();

INSERT INTO AssetCategories (Id, Code, Name, Description, ParentId, DefaultUsefulLifeMonths, DefaultDepreciationMethod, DepreciationRate, DisplayOrder, IsActive, CreatedAt) VALUES
(@assetCat1Id, 'IT', 'Thiết bị CNTT', 'Máy tính, máy in, thiết bị mạng', NULL, 36, 1, 33.33, 1, TRUE, NOW(6)),
(@assetCat2Id, 'OFFICE', 'Thiết bị văn phòng', 'Bàn ghế, tủ, điều hòa', NULL, 60, 1, 20.00, 2, TRUE, NOW(6)),
(@assetCat3Id, 'VEHICLE', 'Phương tiện vận tải', 'Xe ô tô, xe máy', NULL, 96, 1, 12.50, 3, TRUE, NOW(6)),
(@assetCat4Id, 'COMPUTER', 'Máy tính', 'Máy tính để bàn và laptop', @assetCat1Id, 36, 1, 33.33, 1, TRUE, NOW(6)),
(@assetCat5Id, 'PRINTER', 'Máy in & Scanner', 'Máy in, máy scan, máy photocopy', @assetCat1Id, 48, 1, 25.00, 2, TRUE, NOW(6));

-- Insert departments
SET @dept1Id = UUID();
SET @dept2Id = UUID();
SET @dept3Id = UUID();
SET @dept4Id = UUID();

INSERT INTO Departments (Id, Code, Name, Description, ParentId, Address, PhoneNumber, Email, ManagerName, DisplayOrder, IsActive, CreatedAt) VALUES
(@dept1Id, 'HQ', 'Ban Giám đốc', 'Ban lãnh đạo công ty', NULL, 'Tầng 10, Tòa nhà ABC', '024-12345678', 'management@company.com', 'Nguyễn Văn A', 1, TRUE, NOW(6)),
(@dept2Id, 'IT-DEPT', 'Phòng CNTT', 'Phòng Công nghệ thông tin', NULL, 'Tầng 5, Tòa nhà ABC', '024-12345679', 'it@company.com', 'Trần Văn B', 2, TRUE, NOW(6)),
(@dept3Id, 'HR', 'Phòng Nhân sự', 'Phòng Nhân sự và Hành chính', NULL, 'Tầng 3, Tòa nhà ABC', '024-12345680', 'hr@company.com', 'Lê Thị C', 3, TRUE, NOW(6)),
(@dept4Id, 'ACCT', 'Phòng Kế toán', 'Phòng Kế toán - Tài chính', NULL, 'Tầng 4, Tòa nhà ABC', '024-12345681', 'accounting@company.com', 'Phạm Văn D', 4, TRUE, NOW(6));

-- Insert sample assets
SET @asset1Id = UUID();
SET @asset2Id = UUID();
SET @asset3Id = UUID();
SET @asset4Id = UUID();
SET @asset5Id = UUID();

INSERT INTO Assets (Id, Code, Name, Description, CategoryId, DepartmentId, OriginalValue, CurrentValue, AccumulatedDepreciation, AcquisitionDate, UsageStartDate, SerialNumber, Model, Manufacturer, Supplier, Location, Status, UsefulLifeMonths, DepreciationMethod, DepreciationRate, Quantity, Unit, WarrantyMonths, WarrantyEndDate, Barcode, CreatedAt) VALUES
(@asset1Id, 'TS-2024-001', 'MacBook Pro 16 inch', 'MacBook Pro M3 Max 64GB', @assetCat4Id, @dept2Id, 89000000.00, 89000000.00, 0.00, '2024-01-15', '2024-01-16', 'C02XL0XWLVDL', 'MacBook Pro 16 M3 Max', 'Apple', 'FPT Shop', 'Phòng IT - Bàn số 5', 1, 36, 1, 33.33, 1, 'Cái', 12, '2025-01-15', 'TS2024001', NOW(6)),
(@asset2Id, 'TS-2024-002', 'Dell Monitor U2723QE', 'Màn hình Dell UltraSharp 27 4K', @assetCat4Id, @dept2Id, 15000000.00, 15000000.00, 0.00, '2024-01-15', '2024-01-16', 'CN0KHDT92FL', 'U2723QE', 'Dell', 'Dell Vietnam', 'Phòng IT - Bàn số 5', 1, 48, 1, 25.00, 1, 'Cái', 36, '2027-01-15', 'TS2024002', NOW(6)),
(@asset3Id, 'TS-2024-003', 'HP LaserJet Pro M428fdn', 'Máy in đa năng HP LaserJet', @assetCat5Id, @dept3Id, 12000000.00, 12000000.00, 0.00, '2024-02-01', '2024-02-02', 'VNB3L12345', 'M428fdn', 'HP', 'Phong Vũ', 'Phòng Nhân sự', 1, 48, 1, 25.00, 1, 'Cái', 12, '2025-02-01', 'TS2024003', NOW(6)),
(@asset4Id, 'TS-2024-004', 'Bàn làm việc 1.4m', 'Bàn làm việc gỗ công nghiệp', @assetCat2Id, @dept4Id, 3500000.00, 3500000.00, 0.00, '2024-01-10', '2024-01-11', NULL, 'BLV-140', 'Hòa Phát', 'Nội thất Hòa Phát', 'Phòng Kế toán', 1, 60, 1, 20.00, 5, 'Cái', 12, '2025-01-10', 'TS2024004', NOW(6)),
(@asset5Id, 'TS-2024-005', 'Điều hòa Daikin 12000BTU', 'Điều hòa inverter 1 chiều', @assetCat2Id, @dept1Id, 18000000.00, 18000000.00, 0.00, '2024-03-01', '2024-03-02', 'FTKA35UAVMV', 'FTKA35UAVMV', 'Daikin', 'Điện máy xanh', 'Phòng Giám đốc', 1, 60, 1, 20.00, 1, 'Bộ', 24, '2026-03-01', 'TS2024005', NOW(6));

-- Insert sample warranty claim
INSERT INTO AssetWarrantyClaims (Id, AssetId, ClaimNumber, ClaimDate, IssueDescription, Status, Notes, CreatedAt) VALUES
(UUID(), @asset3Id, 'WC-2024-001', '2024-06-15', 'Máy in bị kẹt giấy liên tục, cần bảo hành', 1, 'Đã liên hệ HP Vietnam', NOW(6));

-- ============================================
-- USEFUL QUERIES
-- ============================================


-- Get user permissions
-- SELECT DISTINCT
--     m.Name as MenuName,
--     rmp.CanView, rmp.CanCreate, rmp.CanEdit, rmp.CanDelete, rmp.CanExport, rmp.CanImport
-- FROM Users u
-- LEFT JOIN UserRoles ur ON u.Id = ur.UserId
-- LEFT JOIN UserGroups ug ON u.Id = ug.UserId
-- LEFT JOIN GroupRoles gr ON ug.GroupId = gr.GroupId
-- LEFT JOIN Roles r ON ur.RoleId = r.Id OR gr.RoleId = r.Id
-- LEFT JOIN RoleMenuPermissions rmp ON r.Id = rmp.RoleId
-- LEFT JOIN Menus m ON rmp.MenuId = m.Id
-- WHERE u.Email = 'user@example.com' AND m.IsActive = TRUE;

-- Get menu tree
-- WITH RECURSIVE MenuTree AS (
--     SELECT Id, Name, DisplayName, Icon, Route, `Order`, ParentId, 0 as Level
--     FROM Menus
--     WHERE ParentId IS NULL AND IsDeleted = FALSE
--     UNION ALL
--     SELECT m.Id, m.Name, m.DisplayName, m.Icon, m.Route, m.`Order`, m.ParentId, mt.Level + 1
--     FROM Menus m
--     INNER JOIN MenuTree mt ON m.ParentId = mt.Id
--     WHERE m.IsDeleted = FALSE
-- )
-- SELECT * FROM MenuTree ORDER BY Level, `Order`;
