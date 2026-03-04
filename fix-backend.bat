@echo off
chcp 65001 >nul
echo ========================================
echo   Исправление Backend API
echo ========================================
echo.
echo ИСПРАВЛЕНИЯ:
echo 1. Конфликт имен MasterService - исправлен
echo 2. Поддержка PostgreSQL в Docker - добавлена
echo.

echo Остановка контейнеров...
docker compose down
echo.

echo Запуск контейнеров заново (с исправленным кодом)...
docker compose up -d --build
echo.

echo Ожидание запуска backend (15 секунд)...
timeout /t 15 /nobreak >nul
echo.

echo Проверка статуса контейнеров...
docker ps
echo.

echo Проверка логов backend (последние 20 строк)...
docker compose logs backend --tail 20
echo.

echo ========================================
echo   Проверьте доступность API:
echo   http://localhost:5000/swagger
echo   http://localhost:5000/api/services
echo ========================================
echo.
pause

