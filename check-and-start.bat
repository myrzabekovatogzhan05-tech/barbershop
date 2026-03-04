@echo off
echo Checking Docker containers...
docker ps
echo.
echo Starting frontend server...
cd frontend
start "Frontend Server" cmd /k "python -m http.server 8000"
cd ..
echo.
echo Frontend should be running on http://localhost:8000
echo Backend should be running on http://localhost:5000
echo.
pause








