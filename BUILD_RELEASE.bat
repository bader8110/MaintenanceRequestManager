@echo off
setlocal
cd /d "%~dp0"
set "DOTNET_CLI_HOME=%LOCALAPPDATA%\TAMAM-SDK"
dotnet publish "MaintenanceRequestManager\MaintenanceRequestManager.csproj" -c Release -r win-x64 --self-contained false -o "..\app"
if errorlevel 1 pause
endlocal
