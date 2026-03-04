@echo off
chcp 65001 >nul
echo ========================================
echo   ПРИНУДИТЕЛЬНЫЙ СБРОС БАЗЫ ДАННЫХ
echo ========================================
echo.
echo ВНИМАНИЕ: Это удалит ВСЕ данные и создаст их заново!
echo.
pause

echo [1/5] Остановка контейнеров...
docker compose down
echo.

echo [2/5] Удаление volume с данными PostgreSQL...
docker volume rm barbershop_postgres_data 2>nul
if %errorlevel% neq 0 (
    echo Volume не найден или уже удален, продолжаем...
)
echo.

echo [3/5] Очистка старых образов backend...
docker rmi barbershop-backend 2>nul
echo.

echo [4/5] Запуск контейнеров заново (сборка с нуля)...
docker compose up -d --build --force-recreate
echo.

echo [5/5] Ожидание запуска и инициализации (30 секунд)...
timeout /t 30 /nobreak >nul
echo.

echo ========================================
echo   Проверка статуса контейнеров
echo ========================================
docker ps
echo.

echo ========================================
echo   Логи backend (последние 50 строк)
echo ========================================
docker compose logs backend --tail 50
echo.

echo ========================================
echo   Проверка данных в базе
echo ========================================
echo Проверьте в браузере:
echo   - http://localhost:5000/swagger
echo   - http://localhost:5000/api/services
echo   - http://localhost:5000/api/masters
echo.
pause








