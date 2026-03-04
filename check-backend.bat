@echo off
chcp 65001 >nul
echo ========================================
echo   Проверка Backend API
echo ========================================
echo.

echo Проверка Docker контейнеров...
docker ps -a
echo.

echo Проверка логов backend...
docker compose logs backend --tail 30
echo.

echo Попытка доступа к API...
curl http://localhost:5000/api/services 2>nul
if %errorlevel% neq 0 (
    echo.
    echo API не отвечает! Перезапускаю контейнеры...
    docker compose restart backend
    echo.
    echo Ожидание 10 секунд...
    timeout /t 10 /nobreak >nul
    echo.
    echo Проверка снова...
    curl http://localhost:5000/api/services 2>nul
)
echo.
pause








