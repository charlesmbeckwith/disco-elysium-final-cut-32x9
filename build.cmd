@echo off
setlocal
set "PROJECT=src\DiscoElysium32x9\DiscoElysium32x9.csproj"

if "%BEPINEX_ROOT%"=="" (
  echo Set BEPINEX_ROOT to the game folder containing BepInEx.
  exit /b 1
)

if not exist "%BEPINEX_ROOT%\BepInEx\interop" (
  echo Interop not found at "%BEPINEX_ROOT%\BepInEx\interop".
  echo Run the game once after installing BepInEx IL2CPP.
  exit /b 1
)

dotnet build "%PROJECT%" -c Release /p:BepInExRoot="%BEPINEX_ROOT%"
