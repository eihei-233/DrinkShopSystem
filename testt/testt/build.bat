@echo off
setlocal
cd /d "%~dp0"

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "FW=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
set "ORACLE_DLL=..\packages\Oracle.ManagedDataAccess.Core.2.19.130\lib\netstandard2.0\Oracle.ManagedDataAccess.dll"

if not exist "%CSC%" (
    echo [ERROR] csc.exe not found. Please install .NET Framework 4.7.2 Developer Pack.
    pause
    exit /b 1
)
if not exist "%ORACLE_DLL%" (
    echo [ERROR] Oracle.ManagedDataAccess.dll not found under packages\.
    pause
    exit /b 1
)

if not exist bin mkdir bin

echo [1/2] Compiling DrinkShop.exe ...
"%CSC%" /nologo /target:winexe /out:"bin\DrinkShop.exe" ^
  /r:"%ORACLE_DLL%" ^
  /r:"%FW%\netstandard.dll" ^
  Program.cs Session.cs DbHelper.cs LoginForm.cs RegisterForm.cs MenuForm.cs OrderHistoryForm.cs ^
  Properties\AssemblyInfo.cs Properties\Resources.Designer.cs Properties\Settings.Designer.cs

if errorlevel 1 (
    echo.
    echo [FAILED] Compile errors, see messages above.
    pause
    exit /b 1
)

echo [2/2] Copying Oracle.ManagedDataAccess.dll ...
copy /y "%ORACLE_DLL%" "bin\Oracle.ManagedDataAccess.dll" >nul

echo.
echo ============================================
echo   Build OK  -^>  bin\DrinkShop.exe
echo   Before running, start the database:
echo       docker start oracle-free
echo ============================================
pause
