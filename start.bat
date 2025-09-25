@echo off
echo 🚀 Starting MotoRental API...

REM Check if Docker is installed
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker is not installed. Please install Docker first.
    pause
    exit /b 1
)

REM Check if Docker Compose is installed
docker-compose --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker Compose is not installed. Please install Docker Compose first.
    pause
    exit /b 1
)

REM Create necessary directories
echo 📁 Creating necessary directories...
if not exist uploads mkdir uploads
if not exist logs mkdir logs

REM Stop any existing containers
echo 🛑 Stopping existing containers...
docker-compose down

REM Build and start services
echo 🔨 Building and starting services...
docker-compose up -d --build

REM Wait for services to be ready
echo ⏳ Waiting for services to be ready...
timeout /t 30 /nobreak >nul

REM Check if services are running
echo 🔍 Checking service status...
docker-compose ps

REM Test API endpoint
echo 🧪 Testing API endpoint...
curl -f http://localhost:5000/api/motos >nul 2>&1
if %errorlevel% equ 0 (
    echo ✅ API is responding successfully!
) else (
    echo ⚠️  API might still be starting up. Please wait a moment and check http://localhost:5000/swagger
)

echo.
echo 🎉 MotoRental API is ready!
echo 📋 Access points:
echo    • API: http://localhost:5000
echo    • Swagger UI: http://localhost:5000/swagger
echo    • RabbitMQ Management: http://localhost:15672 (guest/guest)
echo.
echo 📚 For more information, check the README.md and SETUP.md files
echo.
echo 🔧 Useful commands:
echo    • View logs: docker-compose logs -f api
echo    • Stop services: docker-compose down
echo    • Restart services: docker-compose restart
echo.
pause
