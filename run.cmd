@echo off
setlocal
cd /d "%~dp0"

if "%~1"=="" goto sender
if /I "%~1"=="sender" goto sender
if /I "%~1"=="start" goto sender
if /I "%~1"=="build" goto build
if /I "%~1"=="tjbx" goto tjbx
if /I "%~1"=="ports" goto ports
if /I "%~1"=="port" goto ports

echo Perintah:
echo   run              jalankan pengirim serial
echo   run sender       sama dengan run
echo   run build        compile pengirim serial
echo   run tjbx         compile TJBX.Rebuild.exe ke build\controller
echo   run ports        daftar port serial yang terlihat, dan statusnya
exit /b 1

:sender
dotnet run --project TestSender -c Release
exit /b %ERRORLEVEL%

:build
dotnet build TestSender -c Release
exit /b %ERRORLEVEL%

:ports
powershell -NoProfile -Command "Get-PnpDevice -Class Ports | Select-Object Status, FriendlyName | Format-Table -AutoSize"
exit /b %ERRORLEVEL%

:tjbx
if not exist build\controller mkdir build\controller
"%WINDIR%\Microsoft.NET\Framework\v3.5\csc.exe" /nologo /target:exe /out:build\controller\TJBX.Rebuild.exe /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Xml.dll TJBX\*.cs TJBX\Screen\*.cs TJBX\Protocol\*.cs TJBX\Commands\Led\*.cs TJBX\Commands\Ofs\*.cs Properties\AssemblyInfo.cs
if errorlevel 1 exit /b 1
if exist TJBX.local.txt (
  copy /Y TJBX.local.txt build\controller\TJBX.txt >nul
) else (
  copy /Y TJBX.txt build\controller\TJBX.txt >nul
)
exit /b 0
