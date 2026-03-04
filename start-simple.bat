@echo off
echo Starting Barber Shop...
echo.

echo Starting Backend...
start cmd /k "cd backend\BarberShop.API && dotnet run"

timeout /t 5 /nobreak >nul

echo Starting Frontend...
cd frontend
start http://localhost:8000
python -m http.server 8000

pause









