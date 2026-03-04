@echo off
chcp 65001 >nul
setlocal
set "ROOT=%~dp0"
set "ROOT=%ROOT:~0,-1%"

cd /d "%ROOT%"

echo ========================================
echo   Barber Shop — запуск
echo ========================================
echo.

:: Останавливаем старые процессы, чтобы не блокировали сборку
taskkill /F /IM "BarberShop.API.exe" 2>nul
timeout /t 2 /nobreak >nul

echo [1/4] Запуск Backend API...
start "Barber Shop Backend" cmd /k "cd /d \"%ROOT%\backend\BarberShop.API\" && dotnet run"

echo [2/4] Ожидание запуска Backend (около 20 сек)...
timeout /t 20 /nobreak >nul

echo [3/4] Запуск Frontend (сайт на порту 8000)...
where python >nul 2>&1
if errorlevel 1 (
    where py >nul 2>&1
    if errorlevel 1 (
        echo ОШИБКА: Не найден Python. Установите Python с python.org
        echo Или используйте «Запуск через Docker.bat» и убедитесь, что Python установлен.
        pause
        exit /b 1
    )
    start "Barber Shop Frontend" cmd /k "cd /d \"%ROOT%\frontend\" && py -m http.server 8000"
) else (
    start "Barber Shop Frontend" cmd /k "cd /d \"%ROOT%\frontend\" && python -m http.server 8000"
)

echo [4/4] Ожидание Frontend (5 сек)...
timeout /t 5 /nobreak >nul

echo.
echo ========================================
echo   Готово. Открываю сайт в браузере...
echo ========================================
echo   Сайт:    http://localhost:8000
echo   API:     http://localhost:5000
echo   Swagger: http://localhost:5000/swagger
echo ========================================
echo.
echo Если страница не загрузилась — подождите 5–10 сек и обновите (F5).
echo.

start "" "http://localhost:8000"

echo Окна Backend и Frontend можно не закрывать — в них работают серверы.
echo Чтобы остановить проект — закройте оба окна с консолью.
echo.
pause
