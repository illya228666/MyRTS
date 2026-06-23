param(
    [switch]$SmokeTest
)

$ErrorActionPreference = "Stop"

$projectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path

function Resolve-GodotExecutable {
    param(
        [bool]$ConsoleBinary
    )

    if ($env:GODOT_EXE -and (Test-Path -LiteralPath $env:GODOT_EXE)) {
        return $env:GODOT_EXE
    }

    $commands = if ($ConsoleBinary) { @("godot_console", "godot") } else { @("godot", "godot_console") }
    foreach ($command in $commands) {
        $resolved = Get-Command $command -ErrorAction SilentlyContinue
        if ($resolved) {
            return $resolved.Source
        }
    }

    $wingetRoot = Join-Path $env:LOCALAPPDATA "Microsoft\\WinGet\\Packages\\GodotEngine.GodotEngine.Mono_Microsoft.Winget.Source_8wekyb3d8bbwe"
    if (Test-Path -LiteralPath $wingetRoot) {
        $pattern = if ($ConsoleBinary) { "*_console.exe" } else { "*.exe" }
        $candidates = Get-ChildItem -Path $wingetRoot -Recurse -Filter $pattern |
            Where-Object { $_.Name -notlike "*_console.exe" -or $ConsoleBinary } |
            Sort-Object FullName

        if ($candidates) {
            return $candidates[0].FullName
        }
    }

    throw "Godot executable not found. Install Godot Mono or set GODOT_EXE to the full path of Godot_v4.x_mono_win64.exe."
}

$godotExe = Resolve-GodotExecutable -ConsoleBinary:$SmokeTest
$arguments = @("--path", $projectRoot)

if ($SmokeTest) {
    $arguments += "--headless"
    $arguments += "--"
    $arguments += "--smoke-test"
}

& $godotExe @arguments
exit $LASTEXITCODE
