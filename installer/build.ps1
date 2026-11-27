# Builds the add-in in Release - once per supported Revit year that is actually
# installed on this machine - and compiles the Inno Setup installer.
# Requires the .NET 8 SDK and Inno Setup 6 (winget install JRSoftware.InnoSetup).

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $root "RevitGridCreationCommand\RevitGridCreationCommand.csproj"
$stagingRoot = Join-Path $PSScriptRoot "staging"

# 2025 and 2026 both run on .NET 8, so the same source builds for either, just
# linked against that year's RevitAPI/RevitAPIUI (see RevitVersion in the
# .csproj). Add a year here once its Revit API dlls are available to build
# against - earlier years (2024 and before) are on .NET Framework and would
# need a second TargetFramework, not just a different RevitVersion.
$supportedYears = @("2025", "2026")

$builtYears = @()
foreach ($year in $supportedYears) {
    $revitInstallDir = "C:\Program Files\Autodesk\Revit $year"
    if (-not (Test-Path $revitInstallDir)) {
        Write-Host "Skipping $year - $revitInstallDir not found on this machine."
        continue
    }

    $outDir = Join-Path $stagingRoot $year
    if (Test-Path $outDir) { Remove-Item $outDir -Recurse -Force }
    New-Item -ItemType Directory -Path $outDir -Force | Out-Null

    Write-Host "Building $proj for Revit $year (Release)..."
    dotnet build $proj -c Release -p:RevitVersion=$year -o $outDir
    if ($LASTEXITCODE -ne 0) { throw "dotnet build failed for Revit $year" }

    # Only the two files the installer actually ships need to survive in staging.
    Get-ChildItem $outDir | Where-Object {
        $_.Name -notin @("RevitGridCreationCommand.dll", "BasicRevitTest.addin")
    } | Remove-Item -Recurse -Force

    $builtYears += $year
}

if ($builtYears.Count -eq 0) {
    throw "No supported Revit year ($($supportedYears -join ', ')) is installed on this machine - nothing to build."
}
Write-Host "Built for: $($builtYears -join ', ')"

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
