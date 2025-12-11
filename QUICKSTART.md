# Quick Start Guide

## Using Docker (Recommended)

The easiest way to get started is using Docker Compose:

### 1. Start Infrastructure Services

```bash
# Start MySQL, Redis, and Elasticsearch
docker-compose up -d

# Check if all services are healthy
docker-compose ps
```

This will start:
- **MySQL** on port 3306
- **Redis** on port 6379
- **Elasticsearch** on port 9200
- **Kibana** on port 5601

### 2. Update Connection Strings

The default `appsettings.json` is already configured for Docker. If you're using Docker, you can skip this step.

If you're running services locally, update `src/ApiGateway/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=FullstackBoilerplate;User=root;Password=root_password;"
  }
}
```

### 3. Run Database Migrations

```bash
cd src/ApiGateway

# Add migrations
dotnet ef migrations add InitialCreate --context IdentityDbContext --output-dir ../Identity/Data/Migrations
dotnet ef migrations add InitialCreate --context AuthorizationDbContext --output-dir ../Authorization/Data/Migrations

# Apply migrations
dotnet ef database update --context IdentityDbContext
dotnet ef database update --context AuthorizationDbContext
```

### 4. Run the Backend

```bash
cd src/ApiGateway
dotnet run
```

The API will be available at:
- **Swagger UI**: https://localhost:5001
- **API**: https://localhost:5001/api
- **Health Check**: https://localhost:5001/health

### 5. Test the API

#### Register a new user:
```bash
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@example.com",
    "password": "Admin123!",
    "firstName": "Admin",
    "lastName": "User"
  }'
```

#### Login:
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@example.com",
    "password": "Admin123!"
  }'
```

You'll receive an access token and refresh token in the response.

### 6. Access Monitoring Tools

- **Swagger UI**: https://localhost:5001
- **Kibana** (Logs): http://localhost:5601
- **Elasticsearch**: http://localhost:9200

## Manual Setup (Without Docker)

If you prefer to install services manually:

### 1. Install Prerequisites

- MySQL 8.0+
- Redis
- Elasticsearch 7.17+
- .NET 9 SDK

### 2. Configure Services

Update `src/ApiGateway/appsettings.json` with your connection strings.

### 3. Run the Database Schema

```bash
mysql -u root -p < docs/schema.sql
```

### 4. Follow steps 3-6 from Docker setup above

## Frontend Setup (Coming Soon)

The frontend Angular application will be created in the `frontend/` directory with:
- Nx workspace
- Storybook 9
- TailwindCSS
- Playwright e2e tests

## Troubleshooting

### MySQL Connection Issues
```bash
# Check if MySQL is running
docker-compose ps mysql

# View MySQL logs
docker-compose logs mysql
```

### Redis Connection Issues
```bash
# Test Redis connection
docker exec -it fullstack-redis redis-cli ping
# Should return: PONG
```

### Elasticsearch Connection Issues
```bash
# Check Elasticsearch health
curl http://localhost:9200/_cluster/health
```

### Port Already in Use
```bash
# Stop all containers
docker-compose down

# Check what's using the port
netstat -ano | findstr :3306
netstat -ano | findstr :6379
netstat -ano | findstr :9200
```

## Next Steps

1. ✅ Backend is running
2. ⏳ Create frontend Angular application
3. ⏳ Generate API client from OpenAPI
4. ⏳ Build UI components with Storybook
5. ⏳ Implement CRUD screens
6. ⏳ Add e2e tests with Playwright

## Support

For issues, check:
- Logs in `logs/` directory
- Kibana at http://localhost:5601
- Swagger UI at https://localhost:5001
