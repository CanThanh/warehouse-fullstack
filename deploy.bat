@echo off
REM ===========================================
REM Full Stack Deployment Script for Windows
REM ===========================================

echo.
echo ========================================
echo    Full Stack Deployment Script
echo ========================================
echo.

REM Check Docker
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo [ERROR] Docker is not installed. Please install Docker Desktop first.
    exit /b 1
)
echo [OK] Docker is installed

REM Parse arguments
set BUILD_ONLY=false
set SERVICE=

:parse_args
if "%~1"=="" goto end_parse
if "%~1"=="--build-only" set BUILD_ONLY=true
if "%~1"=="--service" set SERVICE=%~2 & shift
shift
goto parse_args
:end_parse

REM Build images
echo.
echo [INFO] Building Docker images...
docker-compose build %SERVICE%
if %errorlevel% neq 0 (
    echo [ERROR] Build failed!
    exit /b 1
)

if "%BUILD_ONLY%"=="true" (
    echo [OK] Build completed!
    exit /b 0
)

REM Stop existing containers
echo.
echo [INFO] Stopping existing containers...
docker-compose down

REM Start containers
echo.
echo [INFO] Starting containers...
docker-compose up -d %SERVICE%

REM Wait for services
echo.
echo [INFO] Waiting for services to start...
timeout /t 15 /nobreak >nul

REM Display status
echo.
echo ========================================
echo    Deployment Completed!
echo ========================================
echo.
echo Access your application:
echo   Frontend:      http://localhost
echo   Backend API:   http://localhost:5000/api
echo   Kibana:        http://localhost:5601
echo.
echo Useful commands:
echo   View logs:     docker-compose logs -f
echo   Stop all:      docker-compose down
echo   Restart:       docker-compose restart
echo.

REM Show running containers
docker-compose ps
