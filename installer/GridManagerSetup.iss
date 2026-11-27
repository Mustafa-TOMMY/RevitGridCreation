#define MyAppName "Grid Manager for Revit"
#define MyAppVersion "1.2.0"
#define MyAppPublisher "Mustafa Abdelhamid"
#define MyAppURL "https://github.com/Mustafa-TOMMY/RevitGridCreation"
#define BuildConfig "Release"

; Each supported Revit year gets its own build, staged by build.ps1 into
; staging\<year>\ (skipped there - and so skipped here - if that year's
; RevitAPI dlls weren't available to build against on the build machine).
; At install time, [Code] only copies a year's files onto a machine that
; actually has that year of Revit installed, so bundling both is harmless
; for someone who only has one.

[Setup]
AppId={{B7E1B6C2-6D3A-4C9E-9F0B-2A6E6F5D7A11}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DisableProgramGroupPage=yes
; Nothing is actually installed under DefaultDirName - the add-in files go
; straight into Revit's per-machine Addins folders (see [Files] below) since
; that is the only place Revit looks for them. This page only hosts the
; uninstall entry and a license/info page, so it is skipped.
UsePreviousAppDir=no
DisableDirPage=yes
PrivilegesRequired=admin
; ProgramData\Autodesk\Revit\Addins is a per-machine location, so an
; elevated install is required to write there.
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=Output
OutputBaseFilename=GridManagerSetup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\unins000.exe

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
#if FileExists("staging\2025\RevitGridCreationCommand.dll")
Source: "staging\2025\RevitGridCreationCommand.dll"; DestDir: "{commonappdata}\Autodesk\Revit\Addins\2025"; Flags: ignoreversion; Check: IsRevit2025Installed
Source: "staging\2025\BasicRevitTest.addin"; DestDir: "{commonappdata}\Autodesk\Revit\Addins\2025"; Flags: ignoreversion; Check: IsRevit2025Installed
#endif

#if FileExists("staging\2026\RevitGridCreationCommand.dll")
Source: "staging\2026\RevitGridCreationCommand.dll"; DestDir: "{commonappdata}\Autodesk\Revit\Addins\2026"; Flags: ignoreversion; Check: IsRevit2026Installed
Source: "staging\2026\BasicRevitTest.addin"; DestDir: "{commonappdata}\Autodesk\Revit\Addins\2026"; Flags: ignoreversion; Check: IsRevit2026Installed
#endif

[Code]
function IsRevitYearInstalled(Year: String): Boolean;
begin
  Result := DirExists(ExpandConstant('{pf}\Autodesk\Revit ') + Year);
end;

function IsRevit2025Installed(): Boolean;
begin
  Result := IsRevitYearInstalled('2025');
end;

function IsRevit2026Installed(): Boolean;
begin
  Result := IsRevitYearInstalled('2026');
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  if not (IsRevit2025Installed or IsRevit2026Installed) then
  begin
    if MsgBox('Autodesk Revit 2025 or 2026 was not found in its default install location. ' +
              'Grid Manager only works as an add-in inside one of those. Continue anyway?',
              mbConfirmation, MB_YESNO) = IDNO then
      Result := False;
  end;
end;
