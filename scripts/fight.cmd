@rem Keep project environment overrides inside a child PowerShell process.
@powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0dev.ps1" %*
@exit /b %ERRORLEVEL%
