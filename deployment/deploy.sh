#!/bin/bash

echo "🚀 TheEducatedGamer Deployment Script"
echo "====================================="

# Check prerequisites
echo "📋 Checking prerequisites..."

# Check .NET
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK not found. Please install .NET 8"
    exit 1
fi

echo "✅ .NET SDK found: $(dotnet --version)"

# Check Node.js
if ! command -v node &> /dev/null; then
    echo "❌ Node.js not found. Please install Node.js"
    exit 1
fi

echo "✅ Node.js found: $(node --version)"

# Build Backend
echo "🔨 Building Backend..."
cd backend/GameCenterAnalytics
dotnet restore
dotnet build -c Release

cd ../API
dotnet restore
dotnet build -c Release

# Build Frontend
echo "🎨 Building Frontend..."
cd ../../frontend/dashboard
npm install
npm run build

cd ../website
npm install
npm run build

echo "✅ Build completed successfully!"

# Run migrations
echo "📊 Setting up database..."
cd ../../backend/API
dotnet ef database update

echo "🎉 Deployment complete!"
echo ""
echo "To start the application:"
echo "1. Backend API: cd backend/API && dotnet run"
echo "2. Dashboard: cd frontend/dashboard && npm start"
echo "3. Website: cd frontend/website && npm start"