@echo off
setlocal
set "PSModuleAnalysisCachePath=%~dp0.runtime\cache\ModuleAnalysisCache"
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0scratch\motion3d-workbench\workbench.ps1" open
set "result=%errorlevel%"
if not "%result%"=="0" pause
exit /b %result%
