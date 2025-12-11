# API Configuration Summary

## Backend API Gateway

**URL**: `https://localhost:5001`

**Available Endpoints**:

### Authentication (Public)
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login
- `POST /api/auth/refresh-token` - Refresh JWT token

### Users (Protected)
- `GET /api/users` - Get paginated users list (with search & sort)
- `GET /api/users/{id}` - Get user by ID
- `POST /api/users` - Create user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user (soft delete)

### Roles (Protected)
- `GET /api/roles` - Get all roles
- `POST /api/roles` - Create role
- `PUT /api/roles/{id}` - Update role
- `DELETE /api/roles/{id}` - Delete role

### Groups (Protected)
- `GET /api/groups` - Get all groups
- `POST /api/groups` - Create group
- `PUT /api/groups/{id}` - Update group
- `DELETE /api/groups/{id}` - Delete group

### Menus (Protected)
- `GET /api/menus` - Get all menus
- `POST /api/menus` - Create menu
- `PUT /api/menus/{id}` - Update menu
- `DELETE /api/menus/{id}` - Delete menu

---

## Frontend Configuration

**Development URL**: `http://localhost:4200`

**API Base URL**: `https://localhost:5001/api`

### Environment Files

**Development** (`environment.ts`):
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:5001/api'
};
```

**Production** (`environment.prod.ts`):
```typescript
export const environment = {
  production: true,
  apiUrl: 'https://your-production-api.com/api'
};
```

### Current API Calls

**AuthService** (`libs/auth/src/lib/services/auth.service.ts`):
- Uses `environment.apiUrl + '/auth'`
- Calls: `/register`, `/login`, `/refresh-token`

**Future API Services** (to be created):
- `UsersService` → `environment.apiUrl + '/users'`
- `RolesService` → `environment.apiUrl + '/roles'`
- `GroupsService` → `environment.apiUrl + '/groups'`
- `MenusService` → `environment.apiUrl + '/menus'`

---

## CORS Configuration

Backend allows requests from:
- `http://localhost:4200` (Angular dev server)

Headers allowed:
- All methods (GET, POST, PUT, DELETE)
- All headers
- Credentials enabled

---

## Summary

✅ **Frontend → Backend connection is CORRECT**
- Frontend calls: `https://localhost:5001/api/auth`
- Backend exposes: `https://localhost:5001/api/auth`
- CORS configured for `http://localhost:4200`

✅ **All API endpoints are properly mapped**
- Authentication: 3 endpoints
- Users: 5 endpoints
- Roles: 4 endpoints
- Groups: 4 endpoints
- Menus: 4 endpoints
- **Total: 20 endpoints**

✅ **Environment configuration created**
- Centralized API URL management
- Easy to switch between dev/prod

**Next step**: Generate OpenAPI client and create service wrappers for CRUD operations.
