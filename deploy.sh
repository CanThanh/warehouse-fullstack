#!/bin/bash

# ===========================================
# Full Stack Deployment Script
# ===========================================

set -e

echo "🚀 Starting Full Stack Deployment..."

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Check Docker is installed
if ! command -v docker &> /dev/null; then
    echo -e "${RED}❌ Docker is not installed. Please install Docker first.${NC}"
    exit 1
fi

if ! command -v docker-compose &> /dev/null; then
    echo -e "${RED}❌ Docker Compose is not installed. Please install Docker Compose first.${NC}"
    exit 1
fi

echo -e "${GREEN}✅ Docker and Docker Compose are installed${NC}"

# Parse arguments
BUILD_ONLY=false
DETACHED=true
SERVICES=""

while [[ $# -gt 0 ]]; do
    case $1 in
        --build-only)
            BUILD_ONLY=true
            shift
            ;;
        --no-detach)
            DETACHED=false
            shift
            ;;
        --service)
            SERVICES="$2"
            shift 2
            ;;
        *)
            shift
            ;;
    esac
done

# Build images
echo -e "${YELLOW}📦 Building Docker images...${NC}"
docker-compose build $SERVICES

if [ "$BUILD_ONLY" = true ]; then
    echo -e "${GREEN}✅ Build completed!${NC}"
    exit 0
fi

# Stop existing containers
echo -e "${YELLOW}🛑 Stopping existing containers...${NC}"
docker-compose down

# Start containers
echo -e "${YELLOW}🚀 Starting containers...${NC}"
if [ "$DETACHED" = true ]; then
    docker-compose up -d $SERVICES
else
    docker-compose up $SERVICES
fi

# Wait for services to be healthy
echo -e "${YELLOW}⏳ Waiting for services to be ready...${NC}"
sleep 10

# Check health
echo -e "${YELLOW}🔍 Checking service health...${NC}"

# Check MySQL
if docker-compose exec -T mysql mysqladmin ping -h localhost &> /dev/null; then
    echo -e "${GREEN}  ✅ MySQL is healthy${NC}"
else
    echo -e "${RED}  ❌ MySQL is not responding${NC}"
fi

# Check Redis
if docker-compose exec -T redis redis-cli ping &> /dev/null; then
    echo -e "${GREEN}  ✅ Redis is healthy${NC}"
else
    echo -e "${RED}  ❌ Redis is not responding${NC}"
fi

# Check Backend
if curl -s http://localhost:5000/health &> /dev/null; then
    echo -e "${GREEN}  ✅ Backend API is healthy${NC}"
else
    echo -e "${YELLOW}  ⏳ Backend API is still starting...${NC}"
fi

# Check Frontend
if curl -s http://localhost/health &> /dev/null; then
    echo -e "${GREEN}  ✅ Frontend is healthy${NC}"
else
    echo -e "${YELLOW}  ⏳ Frontend is still starting...${NC}"
fi

echo ""
echo -e "${GREEN}🎉 Deployment completed!${NC}"
echo ""
echo "📍 Access your application:"
echo "   Frontend:      http://localhost"
echo "   Backend API:   http://localhost:5000/api"
echo "   Kibana:        http://localhost:5601"
echo ""
echo "📋 Useful commands:"
echo "   View logs:     docker-compose logs -f"
echo "   Stop all:      docker-compose down"
echo "   Restart:       docker-compose restart"
