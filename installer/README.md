# Installer

Builds a one-click installer that drops the compiled add-in straight into Revit 2025's per-machine add-ins folder, so end users don't need to build the project or copy files themselves.

```
.\build.ps1      # dotnet build (Release) + compiles Output\GridManagerSetup.exe
```

Requires the .NET 8 SDK and [Inno Setup 6](https://jrsoftware.org/isinfo.php) (`winget install JRSoftware.InnoSetup`). The install step needs admin rights since `%ProgramData%\Autodesk\Revit\Addins\2025` is a machine-wide location.
