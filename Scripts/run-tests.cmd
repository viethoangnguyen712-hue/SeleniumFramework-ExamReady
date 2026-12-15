@echo off
setlocal
pushd "%~dp0.."

echo [1/3] Restore packages...
dotnet restore .\SeleniumFramework.csproj
if errorlevel 1 goto :failed

echo [2/3] Build project...
dotnet build .\SeleniumFramework.csproj --no-restore
if errorlevel 1 goto :failed

echo [3/3] Run Selenium tests...
dotnet test .\SeleniumFramework.csproj --no-build --logger "trx;LogFileName=selenium-tests.trx" --results-directory .\TestResults
if errorlevel 1 goto :failed

echo.
echo Completed. See TestResults folder for TRX, logs and screenshots.
set "EXIT_CODE=0"
goto :end

:failed
set "EXIT_CODE=%ERRORLEVEL%"
if "%EXIT_CODE%"=="0" set "EXIT_CODE=1"
echo.
echo One step failed. Read the first error above before changing code.

:end
popd
exit /b %EXIT_CODE%
