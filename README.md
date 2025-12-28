# DiscoElysium32x9 (IL2CPP)

Ultrawide 32:9 fixes for Disco Elysium (Final Cut) on IL2CPP using BepInEx 6.

## What it does
- Forces full-viewport rects on all cameras in 32:9.
- Widens `GlobalUIFitter` UI layout to match aspect ratio.
- Disables overscan handling when 32:9 is detected.
- Disables the `backgroundCam` used by `AspectUtility`.

## Requirements
- Disco Elysium Final Cut (IL2CPP build).
- BepInEx 6 (Unity IL2CPP) installed in the game folder.
- .NET SDK (6 or 8) for building.

## Build
1) Install BepInEx 6 IL2CPP and run the game once to generate `BepInEx\interop`.
2) Build using one of:

PowerShell:
```powershell
.\build.ps1 -BepInExRoot "D:\SteamLibrary\steamapps\common\Disco Elysium"
```

CMD:
```cmd
set BEPINEX_ROOT=D:\SteamLibrary\steamapps\common\Disco Elysium
build.cmd
```

Output:
- `build\net6.0\DiscoElysium32x9.dll`

## Install
Copy the built DLL into:
`<Game>\BepInEx\plugins`

## Notes
- `ApplyHudFixesNextFrame` is currently a stub until we fully recover the old coroutine body.
