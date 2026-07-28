@echo off
rem Reusable dotnet wrapper: restores standard Windows env vars that are missing
rem in this stripped shell, then forwards all args to the .NET 9 SDK.
setlocal
if "%APPDATA%"=="" set "APPDATA=%USERPROFILE%\AppData\Roaming"
if "%LOCALAPPDATA%"=="" set "LOCALAPPDATA=%USERPROFILE%\AppData\Local"
if "%ProgramData%"=="" set "ProgramData=C:\ProgramData"
if "%ProgramFiles%"=="" set "ProgramFiles=C:\Program Files"
if "%ProgramFiles(x86)%"=="" set "ProgramFiles(x86)=C:\Program Files (x86)"
if "%ProgramW6432%"=="" set "ProgramW6432=C:\Program Files"
"C:\Program Files\dotnet\dotnet.exe" %*
