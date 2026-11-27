# Installer

Builds a one-click installer that drops the compiled add-in straight into Revit's per-machine add-ins folder, so end users don't need to build the project or copy files themselves.

```
.\build.ps1      # builds for each supported year, compiles Output\GridManagerSetup.exe
```

Requires the .NET 8 SDK and [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`winget install JRSoftware.InnoSetup`). The install step needs admin rights since `%ProgramData%\Autodesk\Revit\Addins\<year>` is a machine-wide location.

## Multi-version Revit support

2025 and 2026 both run on .NET 8, so the same source builds for either - just linked against that year's `RevitAPI`/`RevitAPIUI` (`RevitVersion` in the `.csproj`, default `2025`). `build.ps1` builds once per year in `$supportedYears` whose `C:\Program Files\Autodesk\Revit <year>` exists on the *build* machine, staging each output into `staging\<year>\`; years that aren't installed there are skipped, not failed. `GridManagerSetup.iss` only bundles the years actually staged (`#if FileExists`), and at *install* time only copies a year's files onto a machine that actually has that year of Revit (`Check: IsRevit<year>Installed`) - so one installer safely covers users with either, both, or (with a warning) neither.

This machine only has Revit 2025, so the 2026 path is untested against a real Revit 2026 process - the API surface this add-in uses (Grid, Level, View, ExtensibleStorage) has already changed once between versions before, so treat a 2026 build as needing verification, not assumed-working, until it's actually run there.

Earlier years (2024 and before) are on .NET Framework, not .NET 8 - adding one of those needs a second `TargetFramework` (e.g. `net48`), not just a different `RevitVersion`.
