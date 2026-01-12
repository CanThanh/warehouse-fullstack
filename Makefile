# ===========================================
# Makefile - Quick commands for development
# ===========================================

.PHONY: help dev build deploy clean logs

# Default target
help:
	@echo ""
	@echo "========================================="
	@echo "  Available Commands"
	@echo "========================================="
	@echo ""
	@echo "  Development:"
	@echo "    make dev           - Start dev environment (DB only)"
	@echo "    make dev-full      - Start all services in dev mode"
	@echo ""
	@echo "  Build:"
	@echo "    make build         - Build all Docker images"
	@echo "    make build-backend - Build backend image only"
	@echo "    make build-frontend- Build frontend image only"
	@echo ""
	@echo "  Deploy:"
	@echo "    make deploy        - Deploy all services"
	@echo "    make deploy-k8s    - Deploy to Kubernetes"
	@echo ""
	@echo "  Utilities:"
	@echo "    make logs          - View all logs"
	@echo "    make logs-backend  - View backend logs"
	@echo "    make logs-frontend - View frontend logs"
	@echo "    make clean         - Stop and remove all containers"
	@echo "    make prune         - Remove all unused Docker resources"
	@echo ""

# ===================
# Development
# ===================
dev:
	docker-compose up -d mysql redis elasticsearch
	@echo "✅ Development databases started"
	@echo "   MySQL:         localhost:3306"
	@echo "   Redis:         localhost:6379"
	@echo "   Elasticsearch: localhost:9200"

dev-full:
	docker-compose up -d
	@echo "✅ All services started"

# ===================
# Build
# ===================
build:
	docker-compose build

build-backend:
	docker build -f Dockerfile.backend -t fullstack-backend:latest .

build-frontend:
	docker build -f Dockerfile.frontend -t fullstack-frontend:latest .

# ===================
# Deploy
# ===================
deploy:
	docker-compose down
	docker-compose up -d --build
	@echo "✅ Deployment completed"

deploy-k8s:
	kubectl apply -f k8s/app.yaml
	@echo "✅ Kubernetes deployment completed"

# ===================
# Logs
# ===================
logs:
	docker-compose logs -f

logs-backend:
	docker-compose logs -f backend

logs-frontend:
	docker-compose logs -f frontend

# ===================
# Cleanup
# ===================
clean:
	docker-compose down -v
	@echo "✅ All containers stopped and volumes removed"

prune:
	docker system prune -af
	@echo "✅ Docker system pruned"

# ===================
# Database
# ===================
db-shell:
	docker-compose exec mysql mysql -u app_user -papp_password FullstackBoilerplate

db-backup:
	docker-compose exec mysql mysqldump -u root -proot_password FullstackBoilerplate > backup_$$(date +%Y%m%d_%H%M%S).sql
	@echo "✅ Database backup created"

# ===================
# Status
# ===================
status:
	docker-compose ps

health:
	@echo "Checking services health..."
	@curl -s http://localhost:5000/health && echo " ✅ Backend OK" || echo " ❌ Backend DOWN"
	@curl -s http://localhost/health && echo " ✅ Frontend OK" || echo " ❌ Frontend DOWN"
