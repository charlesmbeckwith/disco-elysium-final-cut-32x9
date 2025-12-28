param(
  [string]$BepInExRoot,
  [string]$Configuration = "Release"
)

$project = "src/DiscoElysium32x9/DiscoElysium32x9.csproj"

if ([string]::IsNullOrWhiteSpace($BepInExRoot)) {
  $BepInExRoot = $env:BEPINEX_ROOT
}

if ([string]::IsNullOrWhiteSpace($BepInExRoot)) {
  Write-Error "Set -BepInExRoot or BEPINEX_ROOT to the game folder containing BepInEx."
  exit 1
}

$interopPath = Join-Path $BepInExRoot "BepInEx/interop"
if (-not (Test-Path $interopPath)) {
  Write-Error "Interop not found at $interopPath. Run the game once after installing BepInEx IL2CPP."
  exit 1
}

dotnet build $project -c $Configuration /p:BepInExRoot="$BepInExRoot"
