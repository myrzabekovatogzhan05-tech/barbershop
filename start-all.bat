@echo off
chcp 65001 >nul
echo ========================================
echo   Запуск Barber Shop
echo ========================================
echo.

echo Проверка Docker контейнеров...
docker ps -a
echo.

echo Запуск Docker контейнеров (если не запущены)...
docker compose up -d
echo.

echo Ожидание запуска backend (10 секунд)...
timeout /t 10 /nobreak >nul
echo.

echo Запуск Frontend сервера...
cd frontend
start "Barber Shop Frontend" cmd /k "python -m http.server 8000"
cd ..
echo.

echo ========================================
echo   Проект запущен!
echo ========================================
echo.
echo Backend API: http://localhost:5000
echo Swagger UI: http://localhost:5000/swagger
echo Frontend: http://localhost:8000
echo.
echo Открываю браузер...
timeout /t 2 /nobreak >nul
start http://localhost:8000
echo.
pause








