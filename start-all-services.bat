@echo off
chcp 65001 >nul
echo ========================================
echo   Запуск всех сервисов Barber Shop
echo ========================================
echo.

echo Проверка Docker контейнеров...
docker ps -a
echo.

echo Запуск Docker контейнеров (если не запущены)...
docker compose up -d
echo.

echo Ожидание запуска PostgreSQL (5 секунд)...
timeout /t 5 /nobreak >nul
echo.

echo Запуск Backend API...
cd backend\BarberShop.API
start "Barber Shop Backend API" cmd /k "dotnet run"
cd ..\..
echo.

echo Ожидание запуска Backend (10 секунд)...
timeout /t 10 /nobreak >nul
echo.

echo Запуск Frontend Server...
cd frontend
start "Barber Shop Frontend" cmd /k "python -m http.server 8000"
cd ..
echo.

echo ========================================
echo   Все сервисы запущены!
echo ========================================
echo.
echo Backend API: http://localhost:5000
echo Swagger UI: http://localhost:5000/swagger
echo Frontend UI: http://localhost:8000
echo.
echo Открываю браузер через 3 секунды...
timeout /t 3 /nobreak >nul
start http://localhost:8000
start http://localhost:5000/swagger
echo.
pause






