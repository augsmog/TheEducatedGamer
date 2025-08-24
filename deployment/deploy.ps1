Write-Host "🚀 TheEducatedGamer Deployment Script" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan

# Check prerequisites
Write-Host "📋 Checking prerequisites..." -ForegroundColor Yellow

try {
    $dotnetVersion = dotnet --version
    Write-Host "✅ .NET SDK found: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ .NET SDK not found. Please install .NET 8" -ForegroundColor Red
    exit 1
}

try {
    $nodeVersion = node --version
    Write-Host "✅ Node.js found: $nodeVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ Node.js not found. Please install Node.js" -ForegroundColor Red
    exit 1
}

# Build Backend
Write-Host "🔨 Building Backend..." -ForegroundColor Yellow
Set-Location backend\GameCenterAnalytics
dotnet restore
dotnet build -c Release

Set-Location ..\API
dotnet restore
dotnet build -c Release

# Build Frontend
Write-Host "🎨 Building Frontend..." -ForegroundColor Yellow
Set-Location ..\..\frontend\dashboard
npm install
npm run build

Set-Location ..\website
npm install
npm run build

Write-Host "✅ Build completed successfully!" -ForegroundColor Green

# Database setup
Write-Host "📊 Setting up database..." -ForegroundColor Yellow
Set-Location ..\..\backend\API
dotnet ef database update

Write-Host "🎉 Deployment complete!" -ForegroundColor Green
Write-Host ""
Write-Host "To start the application:" -ForegroundColor Cyan
Write-Host "1. Backend API: cd backend\API && dotnet run"
Write-Host "2. Dashboard: cd frontend\dashboard && npm start"
Write-Host "3. Website: cd frontend\website && npm start"