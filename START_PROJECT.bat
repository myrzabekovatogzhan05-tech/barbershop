@echo off
echo ========================================
echo   Barber Shop - Starting Application
echo ========================================
echo.

echo Starting Backend API...
start "Barber Shop Backend" cmd /k "cd backend\BarberShop.API && dotnet run"

echo Waiting for backend to start...
timeout /t 5 /nobreak >nul

echo Starting Frontend Server...
cd frontend
start "Barber Shop Frontend" cmd /k "python -m http.server 8000"

echo.
echo ========================================
echo   Application Started!
echo ========================================
echo.
echo Backend API: http://localhost:5000
echo Swagger UI: http://localhost:5000/swagger
echo Frontend: http://localhost:8000
echo.
echo Press any key to open browser...
pause >nul

start http://localhost:8000









