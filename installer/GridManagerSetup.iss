#define MyAppName "Grid Manager for Revit"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Mustafa Abdelhamid"
#define MyAppURL "https://github.com/Mustafa-TOMMY/RevitGridCreation"
#define RevitYear "2025"
#define BuildConfig "Release"
#define BuildOutDir "..\RevitGridCreationCommand\bin\" + BuildConfig + "\net8.0-windows"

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
; straight into Revit's per-machine Addins folder (see [Files] below) since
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
Source: "{#BuildOutDir}\RevitGridCreationCommand.dll"; DestDir: "{commonappdata}\Autodesk\Revit\Addins\{#RevitYear}"; Flags: ignoreversion
Source: "{#BuildOutDir}\BasicRevitTest.addin"; DestDir: "{commonappdata}\Autodesk\Revit\Addins\{#RevitYear}"; Flags: ignoreversion

[Code]
function InitializeSetup(): Boolean;
begin
  Result := True;
  if not DirExists(ExpandConstant('{pf}\Autodesk\Revit {#RevitYear}')) then
  begin
    if MsgBox('Autodesk Revit {#RevitYear} was not found in its default install location. ' +
              'Grid Manager only works as an add-in inside Revit {#RevitYear}. Continue anyway?',
              mbConfirmation, MB_YESNO) = IDNO then
      Result := False;
  end;
end;
