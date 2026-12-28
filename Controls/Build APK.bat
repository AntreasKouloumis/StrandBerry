@echo off
title Build StrandBerry
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build.ps1"
set "RESULT=%ERRORLEVEL%"
echo.
pause
exit /b %RESULT%
