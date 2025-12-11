# API Documentation

## Base URL
```
https://localhost:5001/api
```

## Authentication

All protected endpoints require a JWT token in the Authorization header:
```
Authorization: Bearer {access_token}
```

---

## Authentication Endpoints

### Register
Create a new user account.

**Endpoint**: `POST /api/auth/register`

**Request Body**:
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!",
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890"
}
```

**Response** (200 OK):
```json
{
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Validation Rules**:
- Email: Required, valid email format, max 256 characters
- Password: Required, min 8 characters, must contain uppercase, lowercase, number, and special character
- FirstName: Required, max 100 characters
- LastName: Required, max 100 characters
- PhoneNumber: Optional, max 20 characters

---

### Login
Authenticate and receive access/refresh tokens.

**Endpoint**: `POST /api/auth/login`

**Request Body**:
```json
{
  "email": "user@example.com",
  "password": "SecurePass123!",
  "ipAddress": "192.168.1.1",
  "userAgent": "Mozilla/5.0..."
}
```

**Response** (200 OK):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "abc123def456...",
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Error Responses**:
- 400 Bad Request: Invalid credentials
- 400 Bad Request: User account is inactive

---

### Refresh Token
Get a new access token using a refresh token.

**Endpoint**: `POST /api/auth/refresh-token`

**Request Body**:
```json
{
  "refreshToken": "abc123def456...",
  "ipAddress": "192.168.1.1",
  "userAgent": "Mozilla/5.0..."
}
```

**Response** (200 OK):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "xyz789ghi012..."
}
```

**Error Responses**:
- 400 Bad Request: Invalid refresh token
- 400 Bad Request: Refresh token has expired
- 400 Bad Request: User account is inactive

---

## User Management Endpoints

### Get Users
Retrieve a paginated list of users with optional search.

**Endpoint**: `GET /api/users`

**Query Parameters**:
- `pageNumber` (int, default: 1): Page number
- `pageSize` (int, default: 10, max: 100): Items per page
- `searchTerm` (string, optional): Search by email, first name, or last name
- `sortBy` (string, optional): Field to sort by
- `sortDescending` (bool, default: false): Sort direction

**Response** (200 OK):
```json
{
  "items": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "email": "user@example.com",
      "firstName": "John",
      "lastName": "Doe",
      "phoneNumber": "+1234567890",
      "isActive": true,
      "emailConfirmed": false,
      "lastLoginAt": "2025-12-04T10:00:00Z",
      "createdAt": "2025-12-01T10:00:00Z"
    }
  ],
  "totalCount": 100,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 10,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

**Required Permission**: `users.view`

---

### Get User by ID
Retrieve a specific user by ID.

**Endpoint**: `GET /api/users/{id}`

**Response** (200 OK):
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890",
  "isActive": true,
  "emailConfirmed": false,
  "lastLoginAt": "2025-12-04T10:00:00Z",
  "createdAt": "2025-12-01T10:00:00Z"
}
```

**Error Responses**:
- 404 Not Found: User not found

**Required Permission**: `users.view`

---

### Create User
Create a new user.

**Endpoint**: `POST /api/users`

**Request Body**:
```json
{
  "email": "newuser@example.com",
  "password": "SecurePass123!",
  "firstName": "Jane",
  "lastName": "Smith",
  "phoneNumber": "+1234567890",
  "isActive": true
}
```

**Response** (201 Created):
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "newuser@example.com",
  "firstName": "Jane",
  "lastName": "Smith"
}
```

**Required Permission**: `users.create`

---

### Update User
Update an existing user.

**Endpoint**: `PUT /api/users/{id}`

**Request Body**:
```json
{
  "firstName": "Jane",
  "lastName": "Smith",
  "phoneNumber": "+1234567890",
  "isActive": true
}
```

**Response** (200 OK):
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "user@example.com",
  "firstName": "Jane",
  "lastName": "Smith"
}
```

**Required Permission**: `users.edit`

---

### Delete User
Soft delete a user.

**Endpoint**: `DELETE /api/users/{id}`

**Response** (204 No Content)

**Required Permission**: `users.delete`

---

### Assign Roles to User
Assign roles to a user.

**Endpoint**: `PUT /api/users/{id}/roles`

**Request Body**:
```json
{
  "roleIds": [
    "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "4gb96g75-6828-5673-c4gd-3d074g77bgb7"
  ]
}
```

**Response** (200 OK)

**Required Permission**: `users.edit`

---

### Assign Groups to User
Assign groups to a user.

**Endpoint**: `PUT /api/users/{id}/groups`

**Request Body**:
```json
{
  "groupIds": [
    "3fa85f64-5717-4562-b3fc-2c963f66afa6"
  ]
}
```

**Response** (200 OK)

**Required Permission**: `users.edit`

---

## Role Management Endpoints

### Get Roles
Retrieve all roles.

**Endpoint**: `GET /api/roles`

**Response** (200 OK):
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "Admin",
    "description": "Administrator role",
    "isSystemRole": true
  }
]
```

**Required Permission**: `roles.view`

---

### Create Role
Create a new role.

**Endpoint**: `POST /api/roles`

**Request Body**:
```json
{
  "name": "Manager",
  "description": "Manager role with limited access"
}
```

**Response** (201 Created)

**Required Permission**: `roles.create`

---

### Assign Permissions to Role
Assign menu permissions to a role.

**Endpoint**: `PUT /api/roles/{id}/permissions`

**Request Body**:
```json
{
  "permissions": [
    {
      "menuId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "canView": true,
      "canCreate": true,
      "canEdit": true,
      "canDelete": false,
      "canExport": true,
      "canImport": false
    }
  ]
}
```

**Response** (200 OK)

**Required Permission**: `roles.assign_permissions`

---

## Menu Endpoints

### Get Menu Tree
Retrieve the complete menu tree structure (cached in Redis).

**Endpoint**: `GET /api/menus/tree`

**Response** (200 OK):
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "dashboard",
    "displayName": "Dashboard",
    "icon": "dashboard",
    "route": "/dashboard",
    "order": 1,
    "children": []
  }
]
```

---

### Get My Menu
Retrieve menus accessible to the current user based on permissions (cached in Redis).

**Endpoint**: `GET /api/menus/my-menu`

**Response** (200 OK):
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "dashboard",
    "displayName": "Dashboard",
    "icon": "dashboard",
    "route": "/dashboard",
    "permissions": {
      "canView": true,
      "canCreate": false,
      "canEdit": false,
      "canDelete": false
    }
  }
]
```

**Required**: Authenticated user

---

## Search Endpoints

### Search Users
Full-text search for users using Elasticsearch.

**Endpoint**: `POST /api/search/users`

**Request Body**:
```json
{
  "query": "john",
  "pageNumber": 1,
  "pageSize": 10
}
```

**Response** (200 OK):
```json
{
  "items": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "email": "john.doe@example.com",
      "firstName": "John",
      "lastName": "Doe"
    }
  ],
  "totalCount": 5,
  "pageNumber": 1,
  "pageSize": 10
}
```

**Required Permission**: `users.view`

---

## Error Responses

All endpoints may return the following error responses:

### 400 Bad Request
```json
{
  "statusCode": 400,
  "message": "One or more validation failures have occurred.",
  "errors": {
    "Email": ["Email is required", "Invalid email format"],
    "Password": ["Password must be at least 8 characters"]
  }
}
```

### 401 Unauthorized
```json
{
  "statusCode": 401,
  "message": "Unauthorized access"
}
```

### 403 Forbidden
```json
{
  "statusCode": 403,
  "message": "Access forbidden"
}
```

### 404 Not Found
```json
{
  "statusCode": 404,
  "message": "Entity \"User\" (3fa85f64-5717-4562-b3fc-2c963f66afa6) was not found."
}
```

### 500 Internal Server Error
```json
{
  "statusCode": 500,
  "message": "An internal server error occurred"
}
```

---

## Rate Limiting

API endpoints are rate-limited to prevent abuse:
- Authentication endpoints: 5 requests per minute per IP
- Other endpoints: 100 requests per minute per user

---

## Caching

The following endpoints use Redis caching:
- `GET /api/menus/tree` - Cache TTL: 1 hour
- `GET /api/menus/my-menu` - Cache TTL: 1 hour (per user)
- User permissions - Cache TTL: 1 hour (per user)

Cache is automatically invalidated when:
- Menus are created/updated/deleted
- Roles are assigned/removed
- Permissions are modified
