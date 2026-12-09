@echo off
setlocal
cd /d "%~dp0"

if "%~1"=="" goto sender
if /I "%~1"=="sender" goto sender
if /I "%~1"=="start" goto sender
if /I "%~1"=="build" goto build
if /I "%~1"=="tjbx" goto tjbx

echo Perintah:
echo   run              jalankan pengirim serial
echo   run sender       sama dengan run
echo   run build        compile pengirim serial
echo   run tjbx         compile TJBX.exe ke folder bin
exit /b 1

:sender
dotnet run --project TestSender -c Release
exit /b %ERRORLEVEL%

:build
dotnet build TestSender -c Release
exit /b %ERRORLEVEL%

:tjbx
if not exist bin mkdir bin
"%WINDIR%\Microsoft.NET\Framework\v3.5\csc.exe" /nologo /target:exe /out:bin\TJBX.exe /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Xml.dll TJBX\*.cs Properties\AssemblyInfo.cs
if errorlevel 1 exit /b 1
copy /Y TJBX.txt bin\TJBX.txt >nul
exit /b 0
