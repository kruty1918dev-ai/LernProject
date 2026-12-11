@echo off
setlocal
set "DOTNET_ROOT=%USERPROFILE%\.dotnet"
if not exist "%DOTNET_ROOT%\dotnet.exe" (
    >&2 echo .NET SDK not found at "%DOTNET_ROOT%\dotnet.exe".
    exit /b 1
)
pushd "%~dp0" || exit /b 1
"%DOTNET_ROOT%\dotnet.exe" %*
set "taskDotnetExitCode=%ERRORLEVEL%"
popd
exit /b %taskDotnetExitCode%
