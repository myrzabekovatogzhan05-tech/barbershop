@echo off
setlocal EnableDelayedExpansion
cd /d "%~dp0"
set "ROOT=%CD%"
for %%I in ("%ROOT%") do set "ROOT_SHORT=%%~sI"

echo ========================================
echo   Barber Shop - Docker start
echo ========================================
echo.
echo Folder: %ROOT%
echo.

docker info >nul 2>&1
if errorlevel 1 (
    echo [ERROR] Docker not found or not running.
    echo Start Docker Desktop and try again.
    echo.
    pause
    exit /b 1
)

echo [1/4] Starting containers - PostgreSQL and Backend...
docker compose up -d 2>nul
if errorlevel 1 (
    docker-compose up -d 2>nul
    if errorlevel 1 (
        echo [ERROR] docker compose failed. Check Docker Desktop and docker-compose.yml
        echo.
        pause
        exit /b 1
    )
)

echo.
echo [2/4] Waiting for Backend - 20 sec...
timeout /t 20 /nobreak >nul

echo.
echo [3/4] Starting Frontend on port 8000...
start "Barber Shop Frontend" cmd /k powershell -ExecutionPolicy Bypass -File "%~dp0serve-frontend.ps1" -Root "%ROOT_SHORT%\frontend" -Port 8000

echo [4/4] Waiting for Frontend - 5 sec...
timeout /t 5 /nobreak >nul

:OPEN_BROWSER
echo.
echo ========================================
echo   Done.
echo ========================================
echo   Site  http://localhost:8000
echo   API   http://localhost:5000
echo ========================================
echo.

start "" "http://localhost:8000"

echo Do not close the "Barber Shop Frontend" window.
echo To stop - close Frontend window then run "docker compose down"
echo.
pause
