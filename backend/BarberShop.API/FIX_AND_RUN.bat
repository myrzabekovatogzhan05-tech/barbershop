@echo off
echo ============================================
echo   Fixing Database and Starting Backend
echo ============================================
echo.

echo Step 1: Stopping existing processes...
taskkill /F /IM dotnet.exe 2>nul
timeout /t 2 /nobreak >nul

echo Step 2: Deleting old database...
if exist barbershop.db del barbershop.db
if exist barbershop.db-shm del barbershop.db-shm
if exist barbershop.db-wal del barbershop.db-wal

echo Step 3: Building project...
dotnet build
if %ERRORLEVEL% NEQ 0 (
    echo.
    echo Build failed! Please check errors above.
    pause
    exit /b 1
)

echo.
echo Step 4: Starting server with fresh database...
echo.
echo Backend will be available at:
echo   - API: http://localhost:5000
echo   - Swagger: http://localhost:5000/swagger
echo.
echo Press Ctrl+C to stop the server
echo.
dotnet run









