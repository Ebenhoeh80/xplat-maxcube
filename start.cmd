@echo off
setlocal EnableExtensions EnableDelayedExpansion
cd /d "%~dp0"

rem Die App braucht .NET 10 (TargetFramework net10.0). Systeme mit nur .NET 8
rem reichen nicht. Wir suchen daher ein SDK, das 10.x meldet - zuerst im PATH,
rem dann an den ueblichen Installationsorten.
set "DOTNET="

for %%C in (
    "dotnet"
    "%USERPROFILE%\dotnet\dotnet.exe"
    "%ProgramFiles%\dotnet\dotnet.exe"
    "%ProgramFiles(x86)%\dotnet\dotnet.exe"
) do (
    if not defined DOTNET (
        for /f "usebackq tokens=1 delims= " %%V in (`%%~C --list-sdks 2^>nul`) do (
            if not defined DOTNET (
                for /f "tokens=1 delims=." %%M in ("%%V") do (
                    if "%%M"=="10" set "DOTNET=%%~C"
                )
            )
        )
    )
)

if not defined DOTNET (
    echo Kein .NET 10 SDK gefunden. Bitte .NET 10 installieren oder den
    echo lokalen SDK-Pfad in dieser Datei ergaenzen.
    goto :failed
)

echo Verwende SDK: !DOTNET!
rem Die eigene exe (Apphost) traegt das App-Icon. Sie findet die Laufzeit ohne dotnet-Host
rem nur ueber DOTNET_ROOT, wenn das SDK nicht im Standardpfad liegt.
if /i not "!DOTNET!"=="dotnet" for %%D in ("!DOTNET!") do set "DOTNET_ROOT=%%~dpD"
set "APP=src\MaxCube.UI.Desktop\bin\Debug\net10.0\MaxCube.UI.Desktop.exe"

rem Stand der Quelle anzeigen (Version aus Directory.Build.props, Commit falls git vorhanden).
rem Ein Rueckstand gegen origin/main wird nur gemeldet, der Start bleibt unveraendert.
set "APP_VERSION="
for /f "tokens=3 delims=<>" %%V in ('findstr /c:"<Version>" Directory.Build.props') do set "APP_VERSION=%%V"
set "APP_COMMIT="
for /f "delims=" %%H in ('git rev-parse --short HEAD 2^>nul') do set "APP_COMMIT=%%H"
if not defined APP_COMMIT set "APP_COMMIT=ohne git"
echo Stand: Version !APP_VERSION!, Commit !APP_COMMIT!
set "BEHIND="
for /f "delims=" %%N in ('git rev-list --count HEAD..origin/main 2^>nul') do set "BEHIND=%%N"
if defined BEHIND if not "!BEHIND!"=="0" echo WARNUNG: Checkout liegt hinter origin/main. Bitte git pull ausfuehren.

rem Immer inkrementell bauen: eine vorhandene exe oder DLL kann veraltet sein.
echo Baue Solution ...
"!DOTNET!" build MaxCube.slnx --nologo -v:minimal
if errorlevel 1 goto :failed

echo Starte MAX! Cube Local App ...
"!APP!" %*
if errorlevel 1 goto :failed
exit /b 0

:failed
echo.
echo Start fehlgeschlagen. Bitte die Ausgabe oben pruefen.
pause
exit /b 1
