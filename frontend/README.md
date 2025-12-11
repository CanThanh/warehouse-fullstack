# Admin Portal - Angular Frontend

Modern Angular 19 admin portal built with Nx monorepo, TailwindCSS, and Signal-based state management.

## 🚀 Quick Start

```bash
# Install dependencies
npm install

# Start development server
npm start
```

Application will be available at: **http://localhost:4200**

## 📋 Available Scripts

```bash
npm start              # Start development server
npm run build          # Build for development
npm run build:production  # Build for production
npm run lint           # Run linter
npm run storybook      # Run Storybook
npm run build-storybook   # Build Storybook
```

## 🏗️ Architecture

### Nx Monorepo Structure

```
libs/
├── models/      # TypeScript interfaces and types
├── state/       # Signal-based state management
├── auth/        # Authentication (JWT, guards, interceptors)
├── layout/      # Layout components (sidebar, header)
├── ui/          # Shared UI components with Storybook
└── api/         # API client library
```

### Key Features

✅ **Authentication**
- JWT-based authentication
- Login/Register forms
- Auto token refresh
- Protected routes with guards

✅ **State Management**
- Angular Signals for reactive state
- Persistent auth state (localStorage)
- Computed signals for derived state

✅ **Layout**
- Responsive sidebar navigation
- User profile dropdown
- Collapsible menu

✅ **CRUD Screens**
- Users management
- Roles management
- Groups management
- Menus management

## 🎨 Tech Stack

- **Angular 19** - Latest Angular with standalone components
- **Nx 22** - Monorepo tooling
- **TailwindCSS 4** - Utility-first CSS
- **Signals** - Reactive state management
- **Storybook 10** - Component documentation
- **TypeScript 5.9** - Type safety

## 📦 Libraries

### @frontend/models
TypeScript interfaces for User, Role, Group, Menu, Auth, and API responses.

### @frontend/state
Signal-based state management services:
- `AuthStateService` - Authentication state
- `MenuStateService` - Dynamic menu state
- `UiStateService` - Loading and error states

### @frontend/auth
Complete authentication system:
- `AuthService` - Login, register, refresh token
- `authGuard` - Route protection
- `jwtInterceptor` - Attach JWT to requests
- `authErrorInterceptor` - Handle 401/403 errors
- Login and Register components

### @frontend/layout
Application shell components:
- `MainLayoutComponent` - Main layout with sidebar
- `SidebarComponent` - Navigation sidebar
- `HeaderComponent` - Top header with user menu

### @frontend/ui
Shared UI component library with Storybook (ready for components).

### @frontend/api
API client library (ready for OpenAPI code generation).

## 🔌 Backend Integration

### Generate API Client

Once the backend is running at `https://localhost:5001`:

```bash
# Install OpenAPI generator
npm install @openapitools/openapi-generator-cli --save-dev

# Generate TypeScript API client
npx openapi-generator-cli generate \
  -i https://localhost:5001/swagger/v1/swagger.json \
  -g typescript-angular \
  -o libs/api/src/lib/generated \
  --additional-properties=ngVersion=19,supportsES6=true,withInterfaces=true
```

### Update API Base URL

If your backend runs on a different URL, update `API_URL` in:
- `libs/auth/src/lib/services/auth.service.ts`

## 📱 Features

### Dashboard
- Statistics cards (Users, Roles, Groups, Menus)
- Quick action buttons
- Modern card-based layout

### Users Management
- Table view with pagination
- Search functionality
- Role badges
- Active/Inactive status
- Edit and Delete actions

### Roles Management
- Card-based layout
- Permission badges
- Role descriptions

### Groups Management
- Table view with group info
- Role assignments
- Member count

### Menus Management
- Hierarchical menu list
- Path information
- Active/Inactive status

## 🎯 Next Steps

1. **Start Backend API**
   ```bash
   cd ../src/ApiGateway
   dotnet run
   ```

2. **Generate API Client** (see Backend Integration above)

3. **Replace Mock Data** with real API calls in feature components

4. **Implement Forms** for create/edit operations

5. **Add Validation** and error handling

## 📚 Documentation

See [walkthrough.md](file:///C:/Users/ThanhCV/.gemini/antigravity/brain/27c30250-1c9a-42a2-94ec-b94467ae2e3b/walkthrough.md) for detailed documentation of all implemented features.

## 🛠️ Development

### Adding a New Feature

1. Create feature component:
   ```bash
   npx nx g @nx/angular:component --name=my-feature --directory=apps/admin-portal/src/app/features/my-feature --standalone
   ```

2. Add route in `app.routes.ts`

3. Add navigation item in `sidebar.component.ts`

### Adding a New Library

```bash
npx nx g @nx/angular:library --name=my-lib --directory=libs/my-lib --buildable
```

## 📄 License

MIT
