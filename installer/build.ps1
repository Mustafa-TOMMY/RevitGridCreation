# Builds the add-in in Release and compiles the Inno Setup installer.
# Requires the .NET 8 SDK and Inno Setup 6 (winget install JRSoftware.InnoSetup).

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $root "RevitGridCreationCommand\RevitGridCreationCommand.csproj"

Write-Host "Building $proj (Release)..."
dotnet build $proj -c Release
if ($LASTEXITCODE -ne 0) { throw "dotnet build failed" }

$iscc = Get-Command ISCC.exe -ErrorAction SilentlyContinue
if (-not $iscc) {
    $candidates = @(
        "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
        "C:\Program Files (x86)\Inno Setup 6\ISCC.exe",
        "C:\Program Files\Inno Setup 6\ISCC.exe"
    )
    $found = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $found) {
        throw "Inno Setup (ISCC.exe) was not found. Install it with: winget install JRSoftware.InnoSetup"
    }
    $iscc = $found
} else {
    $iscc = $iscc.Source
}

Write-Host "Compiling installer with $iscc..."
& $iscc (Join-Path $PSScriptRoot "GridManagerSetup.iss")
if ($LASTEXITCODE -ne 0) { throw "ISCC compile failed" }

Write-Host "Done: $PSScriptRoot\Output\GridManagerSetup.exe"
