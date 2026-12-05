@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1
if errorlevel 1 (
 echo Install the .NET 8 SDK or use Start_TAMAM.bat from the release package.
 pause
 exit /b 1
)
set "DOTNET_CLI_HOME=%LOCALAPPDATA%\TAMAM-SDK"
dotnet run --project "MaintenanceRequestManager\MaintenanceRequestManager.csproj"
if errorlevel 1 pause
endlocal
