@rem Keep project environment overrides inside a child PowerShell process.
@setlocal
@set "PSModuleAnalysisCachePath=%~dp0...runtimecacheModuleAnalysisCache"
@powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0dev.ps1" %*
@exit /b %ERRORLEVEL%
