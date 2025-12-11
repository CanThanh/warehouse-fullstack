# Fullstack Boilerplate - .NET 9 + Angular 19

A production-ready fullstack boilerplate with comprehensive authentication, authorization, caching, and search capabilities.

## 🏗️ Architecture

### Backend (.NET 9)
- **Pattern**: Vertical Slice Architecture with MediatR
- **Database**: MySQL with EF Core
- **Caching**: Redis (distributed caching)
- **Search**: Elasticsearch
- **Authentication**: JWT (Access + Refresh tokens)
- **Authorization**: Permission-based access control (PBAC)
- **Logging**: Serilog (Console + File + Elasticsearch)
- **API Documentation**: Swagger/OpenAPI v3

### Frontend (Angular 19)
- **Architecture**: Nx Monorepo
- **Components**: Standalone Components
- **State Management**: Signals
- **UI Library**: Component-driven with Storybook 9
- **Styling**: TailwindCSS
- **Testing**: Playwright (e2e)
- **API Client**: Auto-generated from OpenAPI

## 📁 Project Structure

```
Core/
├── src/
│   ├── ApiGateway/              # Main API entry point
│   ├── BuildingBlocks/          # Shared infrastructure
│   │   ├── Abstractions/        # Base entities, interfaces
│   │   ├── Behaviors/           # MediatR pipeline behaviors
│   │   ├── Caching/             # Redis cache service
│   │   ├── Common/              # Result pattern, pagination
│   │   ├── Exceptions/          # Custom exceptions
│   │   ├── Middleware/          # Logging, exception handling
│   │   ├── Persistence/         # Base DbContext
│   │   ├── Search/              # Elasticsearch service
│   │   └── Security/            # JWT, password hashing
│   ├── Identity/                # Authentication module
│   │   ├── Entities/            # User, UserToken
│   │   ├── Features/            # Register, Login, RefreshToken
│   │   └── Data/                # IdentityDbContext
│   ├── Authorization/           # Authorization module
│   │   ├── Entities/            # Role, Group, Menu, Permissions
│   │   ├── Services/            # PermissionService
│   │   └── Data/                # AuthorizationDbContext
│   ├── Users/                   # User management module
│   ├── Roles/                   # Role management module
│   ├── Groups/                  # Group management module
│   ├── Menus/                   # Menu management module
│   └── Search/                  # Search module
└── frontend/
    ├── apps/
    │   └── admin-portal/        # Main Angular app
    └── libs/
        ├── ui/                  # UI components + Storybook
        ├── models/              # TypeScript models
        ├── api/                 # Auto-generated API client
        ├── auth/                # Authentication library
        ├── layout/              # Layout components
        ├── state/               # State management
        └── utils/               # Utilities
```

## 🚀 Getting Started

### Prerequisites

- **.NET 9 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/9.0)
- **Node.js 20+** - [Download](https://nodejs.org/)
- **MySQL 8.0+** - [Download](https://dev.mysql.com/downloads/mysql/)
- **Redis** - [Download](https://redis.io/download)
- **Elasticsearch 7.17+** - [Download](https://www.elastic.co/downloads/elasticsearch)

### Backend Setup

1. **Install MySQL and create database**:
   ```sql
   CREATE DATABASE FullstackBoilerplate;
   ```

2. **Start Redis**:
   ```bash
   # Windows (with Redis installed)
   redis-server
   
   # Or use Docker
   docker run -d -p 6379:6379 redis:latest
   ```

3. **Start Elasticsearch**:
   ```bash
   # Or use Docker
   docker run -d -p 9200:9200 -e "discovery.type=single-node" elasticsearch:7.17.0
   ```

4. **Update connection strings** in `src/ApiGateway/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Port=3306;Database=FullstackBoilerplate;User=root;Password=YOUR_PASSWORD;"
     },
     "Redis": {
       "Configuration": "localhost:6379"
     },
     "Elasticsearch": {
       "Uri": "http://localhost:9200"
     }
   }
   ```

5. **Run database migrations**:
   ```bash
   cd src/ApiGateway
   dotnet ef migrations add InitialCreate --context IdentityDbContext --output-dir ../Identity/Data/Migrations
   dotnet ef migrations add InitialCreate --context AuthorizationDbContext --output-dir ../Authorization/Data/Migrations
   dotnet ef database update --context IdentityDbContext
   dotnet ef database update --context AuthorizationDbContext
   ```

6. **Run the API**:
   ```bash
   cd src/ApiGateway
   dotnet run
   ```

   The API will be available at:
   - **Swagger UI**: https://localhost:5001
   - **API**: https://localhost:5001/api

### Frontend Setup

1. **Install dependencies**:
   ```bash
   cd frontend
   npm install
   ```

2. **Generate API client from OpenAPI**:
   ```bash
   npm run generate-api-client
   ```

3. **Run the application**:
   ```bash
   npm start
   ```

   The app will be available at: http://localhost:4200

4. **Run Storybook**:
   ```bash
   npm run storybook
   ```

   Storybook will be available at: http://localhost:6006

5. **Run e2e tests**:
   ```bash
   npm run e2e
   ```

## 🔐 Authentication Flow

1. **Register**: `POST /api/auth/register`
   ```json
   {
     "email": "user@example.com",
     "password": "SecurePass123!",
     "firstName": "John",
     "lastName": "Doe"
   }
   ```

2. **Login**: `POST /api/auth/login`
   ```json
   {
     "email": "user@example.com",
     "password": "SecurePass123!"
   }
   ```
   
   Response:
   ```json
   {
     "accessToken": "eyJ...",
     "refreshToken": "abc123...",
     "userId": "guid",
     "email": "user@example.com",
     "firstName": "John",
     "lastName": "Doe"
   }
   ```

3. **Refresh Token**: `POST /api/auth/refresh-token`
   ```json
   {
     "refreshToken": "abc123..."
   }
   ```

## 🎯 Features

### Backend Features
- ✅ JWT Authentication with refresh tokens
- ✅ Permission-based access control
- ✅ Role-based access control (RBAC)
- ✅ Group-based role assignments
- ✅ Dynamic menu system
- ✅ Redis caching with automatic invalidation
- ✅ Elasticsearch full-text search
- ✅ Structured logging (Serilog)
- ✅ Request/Response logging middleware
- ✅ Global exception handling
- ✅ Correlation ID tracking
- ✅ Health checks
- ✅ Soft delete support
- ✅ Audit fields (CreatedAt, UpdatedAt, etc.)
- ✅ FluentValidation
- ✅ AutoMapper
- ✅ Swagger/OpenAPI documentation

### Frontend Features
- ✅ Standalone components
- ✅ Signal-based state management
- ✅ JWT token management
- ✅ Auth & permission guards
- ✅ Permission-based UI controls
- ✅ Dynamic sidebar menu
- ✅ CRUD screens (Users, Roles, Groups, Menus)
- ✅ Storybook component library
- ✅ TailwindCSS styling
- ✅ Playwright e2e testing
- ✅ Auto-generated API client

## 📊 Database Schema

### Identity Module
- **Users**: User accounts
- **UserTokens**: Refresh tokens

### Authorization Module
- **Roles**: User roles
- **Groups**: User groups
- **Menus**: Navigation menus (tree structure)
- **RoleMenuPermissions**: Role permissions per menu (CRUD)
- **UserRoles**: User-role assignments
- **UserGroups**: User-group assignments
- **GroupRoles**: Group-role assignments

## 🔧 Configuration

### JWT Settings
```json
{
  "Jwt": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "FullstackBoilerplate",
    "Audience": "FullstackBoilerplateClient",
    "AccessTokenExpirationMinutes": "60",
    "RefreshTokenExpirationDays": "7"
  }
}
```

### Redis Cache Keys
- `cache:menu-tree` - Menu tree structure
- `cache:user:{userId}:permissions` - User permissions
- `cache:role:{roleId}:permissions` - Role permissions
- `cache:user:{userId}:menu` - User menu
- `cache:token:blacklist:{token}` - Token blacklist

### Elasticsearch Indices
- `users` - User search index
- `menus` - Menu search index
- `logs-{yyyy-MM}` - Application logs

## 🧪 Testing

### Backend
```bash
cd src/ApiGateway
dotnet test
```

### Frontend
```bash
cd frontend
npm run test              # Unit tests
npm run e2e               # E2e tests with Playwright
npm run build-storybook   # Build Storybook
```

## 📝 API Documentation

Once the API is running, visit:
- **Swagger UI**: https://localhost:5001

All endpoints are documented with request/response schemas.

## 🛠️ Development

### Adding a New Module

1. Create a new class library project
2. Add entities and DbContext
3. Implement features using Vertical Slice pattern
4. Add MediatR handlers and validators
5. Register in ApiGateway Program.cs
6. Add API endpoints

### Adding a New Permission

1. Add constant to `Authorization/Constants/Permissions.cs`
2. Assign to roles via `RoleMenuPermissions`
3. Use in frontend with `HasPermission` directive

## 🚢 Deployment

### Backend
```bash
cd src/ApiGateway
dotnet publish -c Release -o ./publish
```

### Frontend
```bash
cd frontend
npm run build:production
```

## 📄 License

MIT License - feel free to use this boilerplate for your projects!

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## ☕ Sponsor This Project

If you find this project helpful, consider buying me a coffee!

[![Buy Me A Coffee](https://img.shields.io/badge/Buy%20Me%20A%20Coffee-F7DF1E?style=for-the-badge&logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/thanhcv)

Your support helps me maintain and improve this project. Thank you! 🙏

## 📧 Support

For issues and questions, please create an issue in the repository.
