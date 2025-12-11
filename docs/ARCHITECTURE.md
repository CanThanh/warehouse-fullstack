# Architecture Documentation

## Overview

This boilerplate implements a modern, scalable fullstack architecture with clear separation of concerns and industry best practices.

## Backend Architecture

### Vertical Slice Architecture

Instead of traditional layered architecture, we use **Vertical Slice Architecture** where each feature is self-contained:

```
Identity/
├── Features/
│   ├── Register/
│   │   ├── RegisterCommand.cs        # Command + Handler
│   │   └── RegisterCommandValidator.cs
│   ├── Login/
│   │   ├── LoginCommand.cs
│   │   └── LoginCommandValidator.cs
│   └── RefreshToken/
│       ├── RefreshTokenCommand.cs
│       └── RefreshTokenCommandValidator.cs
├── Entities/
│   ├── User.cs
│   └── UserToken.cs
└── Data/
    └── IdentityDbContext.cs
```

**Benefits**:
- Features are independent and easy to understand
- Changes are localized to a single slice
- Easy to test and maintain
- New developers can quickly understand one feature at a time

### MediatR Pipeline

All requests flow through MediatR with pipeline behaviors:

```
Request → Logging → Validation → Handler → Response
```

**Pipeline Behaviors**:
1. **LoggingBehavior**: Logs request/response with timing
2. **ValidationBehavior**: Validates using FluentValidation
3. **TransactionBehavior**: Wraps in database transaction (if needed)

### Modular Monolith

The application is split into independent modules:

- **BuildingBlocks**: Shared infrastructure
- **Identity**: Authentication
- **Authorization**: Permission-based access control
- **Users**: User management
- **Roles**: Role management
- **Groups**: Group management
- **Menus**: Menu management
- **Search**: Elasticsearch integration

Each module has its own:
- Entities
- DbContext
- Features (commands/queries)
- Validators

### Database Strategy

**Multi-Context Approach**:
- `IdentityDbContext`: User authentication data
- `AuthorizationDbContext`: Roles, permissions, menus

**Benefits**:
- Clear boundaries between modules
- Independent migrations
- Can be split into microservices later

**Patterns Used**:
- **Soft Delete**: Entities are marked as deleted, not removed
- **Audit Fields**: CreatedAt, CreatedBy, UpdatedAt, UpdatedBy
- **Query Filters**: Automatically filter soft-deleted entities

### Caching Strategy

**Redis Distributed Cache** with strategic caching:

```
cache:menu-tree                    # TTL: 1 hour
cache:user:{userId}:permissions    # TTL: 1 hour
cache:role:{roleId}:permissions    # TTL: 1 hour
cache:user:{userId}:menu           # TTL: 1 hour
```

**Cache Invalidation**:
- Automatic invalidation on entity updates
- Manual invalidation via `ICacheService`
- Cascade invalidation (e.g., role update → invalidate all users with that role)

### Search Strategy

**Elasticsearch** for full-text search:

**Indices**:
- `users`: User search (email, name)
- `menus`: Menu search
- `logs-{yyyy-MM}`: Application logs

**Sync Strategy**:
- Real-time indexing on CRUD operations
- Background worker for bulk reindexing
- Eventual consistency acceptable

### Logging Strategy

**Serilog** with multiple sinks:

1. **Console**: Development debugging
2. **File**: Persistent logs (`logs/log-{date}.txt`)
3. **Elasticsearch**: Centralized logging for production

**Log Levels**:
- **Trace**: Very detailed, development only
- **Debug**: Detailed information
- **Information**: General flow
- **Warning**: Unexpected but handled
- **Error**: Errors and exceptions
- **Critical**: System failures

**Structured Logging**:
```csharp
_logger.LogInformation(
    "User {UserId} logged in from {IpAddress}",
    userId,
    ipAddress);
```

### Security

**Authentication**:
- JWT tokens (Access + Refresh)
- Access token: 1 hour expiration
- Refresh token: 7 days expiration
- Token rotation on refresh

**Authorization**:
- Permission-based access control (PBAC)
- Granular permissions (view, create, edit, delete, export, import)
- Role → Menu → Permissions mapping
- User → Role (direct)
- User → Group → Role (indirect)

**Password Security**:
- PBKDF2 with salt
- 100,000 iterations
- 256-bit hash

### Middleware Pipeline

```
Request
  ↓
CorrelationIdMiddleware      # Add correlation ID
  ↓
RequestLoggingMiddleware     # Log request/response
  ↓
ExceptionHandlingMiddleware  # Global exception handling
  ↓
Authentication               # JWT validation
  ↓
Authorization                # Permission checks
  ↓
Endpoint
```

## Frontend Architecture

### Nx Monorepo

**Structure**:
```
frontend/
├── apps/
│   └── admin-portal/        # Main application
└── libs/
    ├── ui/                  # Reusable UI components
    ├── models/              # TypeScript models
    ├── api/                 # Auto-generated API client
    ├── auth/                # Authentication logic
    ├── layout/              # Layout components
    ├── state/               # State management
    └── utils/               # Utilities
```

**Benefits**:
- Code sharing across apps
- Consistent tooling
- Dependency graph visualization
- Affected command for CI/CD

### Standalone Components

All components use Angular's standalone API:

```typescript
@Component({
  selector: 'app-button',
  standalone: true,
  imports: [CommonModule],
  template: `...`
})
export class ButtonComponent { }
```

**Benefits**:
- No NgModules needed
- Explicit dependencies
- Better tree-shaking
- Easier to understand

### Signal-Based State

Using Angular Signals for reactive state:

```typescript
export class AuthService {
  private userSignal = signal<User | null>(null);
  user = this.userSignal.asReadonly();
  
  isAuthenticated = computed(() => this.user() !== null);
}
```

**Benefits**:
- Fine-grained reactivity
- Better performance
- Simpler than RxJS for state
- Type-safe

### Component-Driven Development

**Storybook** for building UI components in isolation:

```typescript
export default {
  title: 'Components/Button',
  component: ButtonComponent,
} as Meta;

export const Primary: Story = {
  args: {
    label: 'Click me',
    variant: 'primary'
  }
};
```

**Benefits**:
- Visual testing
- Component documentation
- Design system enforcement
- Faster development

### Permission-Based UI

**Directive Approach**:
```html
<button *hasPermission="'users.create'">
  Create User
</button>
```

**Guard Approach**:
```typescript
{
  path: 'users',
  canActivate: [authGuard, permissionGuard('users.view')],
  loadComponent: () => import('./users.component')
}
```

## Design Patterns

### CQRS (Command Query Responsibility Segregation)

Separate read and write operations:

**Commands** (Write):
```csharp
public record CreateUserCommand(...) : IRequest<Result<UserResponse>>;
```

**Queries** (Read):
```csharp
public record GetUsersQuery(...) : IRequest<PagedResult<UserDto>>;
```

### Repository Pattern

Abstracted through EF Core DbContext:
```csharp
public class IdentityDbContext : BaseDbContext
{
    public DbSet<User> Users => Set<User>();
}
```

### Result Pattern

Explicit success/failure handling:
```csharp
var result = await _mediator.Send(command);
if (result.IsSuccess)
    return Ok(result.Value);
else
    return BadRequest(result.Error);
```

### Specification Pattern

For complex queries (can be added):
```csharp
public class ActiveUsersSpecification : Specification<User>
{
    public override Expression<Func<User, bool>> ToExpression()
        => user => user.IsActive && !user.IsDeleted;
}
```

## Scalability Considerations

### Horizontal Scaling

- **Stateless API**: All state in database/cache
- **Redis**: Distributed cache for multi-instance
- **Load Balancer**: Can add multiple API instances

### Vertical Scaling

- **Database**: MySQL can scale vertically
- **Elasticsearch**: Add more nodes
- **Redis**: Increase memory

### Microservices Migration

Each module can become a microservice:
1. Extract module to separate project
2. Add API gateway (Ocelot, YARP)
3. Use message bus (RabbitMQ, Kafka)
4. Implement distributed transactions (Saga pattern)

## Performance Optimizations

1. **Caching**: Redis for frequently accessed data
2. **Indexing**: Database indexes on foreign keys, search fields
3. **Pagination**: All list endpoints support paging
4. **Lazy Loading**: Angular routes lazy loaded
5. **Query Optimization**: EF Core query optimization
6. **Connection Pooling**: Built into EF Core
7. **Async/Await**: All I/O operations async

## Testing Strategy

### Backend
- **Unit Tests**: Test handlers in isolation
- **Integration Tests**: Test with real database
- **API Tests**: Test endpoints with WebApplicationFactory

### Frontend
- **Unit Tests**: Jest for component logic
- **E2E Tests**: Playwright for user flows
- **Visual Tests**: Storybook visual regression

## Deployment

### Backend
- **Docker**: Containerize API
- **Kubernetes**: Orchestration
- **Azure App Service**: PaaS option
- **AWS ECS**: Container service

### Frontend
- **Static Hosting**: S3, Azure Blob, Netlify
- **CDN**: CloudFront, Azure CDN
- **Docker**: Nginx container

## Monitoring

- **Application Insights**: Azure monitoring
- **Elasticsearch + Kibana**: Log aggregation
- **Health Checks**: Built-in health endpoints
- **Metrics**: Can add Prometheus

## Security Best Practices

1. ✅ JWT with short expiration
2. ✅ Refresh token rotation
3. ✅ Password hashing (PBKDF2)
4. ✅ CORS configuration
5. ✅ HTTPS only
6. ✅ Input validation
7. ✅ SQL injection prevention (EF Core)
8. ✅ XSS prevention (Angular sanitization)
9. ✅ CSRF protection (SameSite cookies)
10. ✅ Rate limiting (can be added)

## Future Enhancements

- [ ] Rate limiting middleware
- [ ] API versioning
- [ ] GraphQL endpoint
- [ ] Real-time with SignalR
- [ ] Multi-tenancy support
- [ ] Audit logging
- [ ] Data encryption at rest
- [ ] OAuth2/OpenID Connect
- [ ] Mobile app (React Native)
- [ ] Background jobs (Hangfire)
