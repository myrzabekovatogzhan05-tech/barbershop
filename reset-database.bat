@echo off
chcp 65001 >nul
echo ========================================
echo   Сброс и переинициализация базы данных
echo ========================================
echo.
echo ВНИМАНИЕ: Это удалит все данные и создаст их заново!
echo.
pause

echo Остановка контейнеров...
docker compose down
echo.

echo Удаление volume с данными PostgreSQL...
docker volume rm barbershop_postgres_data 2>nul
echo.

echo Запуск контейнеров заново...
docker compose up -d --build
echo.

echo Ожидание запуска (20 секунд)...
timeout /t 20 /nobreak >nul
echo.

echo Проверка статуса...
docker ps
echo.

echo Проверка логов backend...
docker compose logs backend --tail 30
echo.

echo ========================================
echo   База данных переинициализирована!
echo   Проверьте http://localhost:5000/swagger
echo ========================================
echo.
pause








