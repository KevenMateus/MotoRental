#!/bin/bash

echo "🚀 Starting MotoRental API..."

# Check if Docker is installed
if ! command -v docker &> /dev/null; then
    echo "❌ Docker is not installed. Please install Docker first."
    exit 1
fi

# Check if Docker Compose is installed
if ! command -v docker-compose &> /dev/null; then
    echo "❌ Docker Compose is not installed. Please install Docker Compose first."
    exit 1
fi

# Create necessary directories
echo "📁 Creating necessary directories..."
mkdir -p uploads logs

# Stop any existing containers
echo "🛑 Stopping existing containers..."
docker-compose down

# Build and start services
echo "🔨 Building and starting services..."
docker-compose up -d --build

# Wait for services to be ready
echo "⏳ Waiting for services to be ready..."
sleep 30

# Check if services are running
echo "🔍 Checking service status..."
docker-compose ps

# Test API endpoint
echo "🧪 Testing API endpoint..."
if curl -f http://localhost:5000/api/motos > /dev/null 2>&1; then
    echo "✅ API is responding successfully!"
else
    echo "⚠️  API might still be starting up. Please wait a moment and check http://localhost:5000/swagger"
fi

echo ""
echo "🎉 MotoRental API is ready!"
echo "📋 Access points:"
echo "   • API: http://localhost:5000"
echo "   • Swagger UI: http://localhost:5000/swagger"
echo "   • RabbitMQ Management: http://localhost:15672 (guest/guest)"
echo ""
echo "📚 For more information, check the README.md and SETUP.md files"
echo ""
echo "🔧 Useful commands:"
echo "   • View logs: docker-compose logs -f api"
echo "   • Stop services: docker-compose down"
echo "   • Restart services: docker-compose restart"
