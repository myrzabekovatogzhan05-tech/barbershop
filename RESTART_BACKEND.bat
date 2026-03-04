@echo off
echo Stopping existing backend processes...
taskkill /F /IM dotnet.exe 2>nul
timeout /t 2 /nobreak >nul

echo Starting Barber Shop Backend...
echo.
cd backend\BarberShop.API
dotnet build
if %ERRORLEVEL% EQU 0 (
    echo.
    echo Build successful! Starting server...
    echo.
    dotnet run
) else (
    echo.
    echo Build failed! Please check errors above.
    pause
)









