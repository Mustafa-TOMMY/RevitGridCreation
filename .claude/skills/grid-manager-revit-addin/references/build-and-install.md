# Build, multi-version support, and the installer

## `RevitVersion` and why the DLL isn't redistributed

`RevitGridCreationCommand.csproj` references `RevitAPI.dll`/`RevitAPIUI.dll`
with `<Private>False</Private>` from
`C:\Program Files\Autodesk\Revit $(RevitVersion)\...`, where `RevitVersion`
defaults to `2025`. `<Private>False</Private>` means these DLLs are **not**
copied to the output folder - the add-in relies on Revit's own process
already having them loaded, which is why a single compiled
`RevitGridCreationCommand.dll` can in principle run inside a different
Revit year than it was compiled against, as long as the API surface it
actually uses hasn't changed between those years.

2025 and 2026 both run on **.NET 8**, so the same source builds for either
just by passing a different `RevitVersion`:

```
dotnet build RevitGridCreationCommand.csproj -c Release -p:RevitVersion=2026
```

Earlier years (2024 and before) are on **.NET Framework**, not .NET 8 -
supporting one of those needs a second `TargetFramework` (e.g. `net48`) in
the csproj, not just a different `RevitVersion`. Don't assume `RevitVersion`
alone extends support arbitrarily far back.

## `installer/build.ps1` - builds once per year actually installed

The build script loops over `$supportedYears` (currently `2025`, `2026`) and,
for each year whose `C:\Program Files\Autodesk\Revit <year>` exists **on the
build machine**, builds with `-p:RevitVersion=<year> -o <outDir>` and copies
just `RevitGridCreationCommand.dll` + `BasicRevitTest.addin` into
`installer\staging\<year>\`. A year with no local Revit install is *skipped*,
not failed - the script still succeeds and produces an installer covering
whichever year(s) it could build. This means: if you're working on a machine
with only Revit 2025 installed, a 2026 build simply won't exist in staging
until run on a machine that has 2026 - **that path is unverified, not just
untested**, since the API surface this add-in uses has already changed once
between Revit versions before (`Grid.Location`/`LocationCurve`, see
pitfalls). Don't claim 2026 support works without actually building and
running it there.

## `GridManagerSetup.iss` - bundle what was built, install what's present

Two separate conditions, easy to conflate:

- **Compile-time** (`#if FileExists("staging\<year>\...")`): only bundle a
  year's files into the installer if `build.ps1` actually staged them. If
  2026 wasn't built, its `[Files]` block doesn't exist in the compiled
  installer at all.
- **Install-time** (`Check: IsRevit<year>Installed`): even if a year's files
  *are* bundled, only copy them onto the **end user's** machine if that
  Revit year is actually installed there (checked via
  `DirExists({pf}\Autodesk\Revit <year>)`). One installer safely covers a
  user with 2025 only, 2026 only, or both.

`PrivilegesRequired=admin` because
`%ProgramData%\Autodesk\Revit\Addins\<year>` is a per-machine location.
`installer\build.ps1` wraps both the dotnet build(s) and the `ISCC` compile
in one script - prefer running that over invoking either step manually, so
staging always reflects the current source.

## Testing an installer change for real

A silent install (`/VERYSILENT /SUPPRESSMSGBOXES`) is useful for your own
automated verification, but **don't ship that as the instructions a real
user follows** - they should see the normal wizard with a progress bar, not
nothing happening. Also: an installer can't overwrite files Revit currently
has loaded/locked - if you test-reinstall while Revit is open, the copy can
silently fail (Inno Setup's `ignoreversion` flag doesn't help here); close
Revit first, reinstall, then relaunch Revit so the new `.addin` manifest is
actually read (Revit only scans its Addins folder at startup, so a session
already running won't pick up a reinstall until it's restarted).
