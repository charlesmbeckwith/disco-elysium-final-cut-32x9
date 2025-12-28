Build notes (BepInEx 6 IL2CPP)

Prereqs
- BepInEx 6 IL2CPP installed for the game.
- Generated interop assemblies in `BepInEx\interop`.

Project layout
- `src\DiscoElysium32x9` contains the IL2CPP plugin source.
- `build` receives compiled DLLs.

Build
1) Set `BepInExRoot` in `src\DiscoElysium32x9\DiscoElysium32x9.csproj`.
2) Build:
   `dotnet build src\DiscoElysium32x9\DiscoElysium32x9.csproj -c Release`

Alternative (scripts)
- PowerShell:
  `.\build.ps1 -BepInExRoot "D:\SteamLibrary\steamapps\common\Disco Elysium"`
- CMD:
  `set BEPINEX_ROOT=D:\SteamLibrary\steamapps\common\Disco Elysium`
  `build.cmd`

Output
- The DLL will be in `build\DiscoElysium32x9.dll`.

Notes
- `ApplyHudFixesNextFrame` is currently a stub until we extract the iterator body from the old mod.
