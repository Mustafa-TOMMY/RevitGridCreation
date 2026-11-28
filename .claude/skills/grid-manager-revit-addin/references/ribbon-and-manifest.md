# The .addin manifest and ribbon button

## `Type="Command"` vs `Type="Application"`

A Revit `.addin` manifest entry of `Type="Command"` pointing straight at an
`IExternalCommand` gets **no ribbon UI of its own** - Revit lists it under
the generic **Add-Ins tab > External Tools** dropdown by default. That's easy
to miss as a user (confirmed by testing: a real install was found correctly
loaded, button correctly registered, and still invisible to a user who
didn't think to open that dropdown).

This project's manifest (`BasicRevitTest.addin`) is instead
`Type="Application"`, pointing at `RibbonApp` (`RibbonApp.cs`), an
`IExternalApplication`:

```xml
<AddIn Type="Application">
  <Name>Grid Manager</Name>
  <Assembly>RevitGridCreationCommand.dll</Assembly>
  <FullClassName>RevitGridCreationCommand.RibbonApp</FullClassName>
  <AddInId>7C2E6B8F-3A14-4B6D-9E2F-5D8C1A9B4E60</AddInId>
  ...
</AddIn>
```

`RibbonApp.OnStartup` creates a dedicated ribbon panel
(`application.CreateRibbonPanel("Grid Manager")`, which lands on the Add-Ins
tab) and adds a `PushButtonData` pointing at `MainClass`
(`RevitGridCreationCommand.MainClass`) - the actual `IExternalCommand` that
does the work. **`MainClass` is never referenced directly by the manifest at
all** - only indirectly, through the button data `RibbonApp` constructs. If
you ever need to add a second command, give it its own `PushButtonData` in
`RibbonApp.OnStartup` rather than adding a second `Type="Command"` manifest
entry (which would just recreate the "buried in External Tools" problem for
that command).

## The ribbon icon

`RibbonApp.TrySetIcon` loads `Resources/icon32.png` / `icon16.png` via a
`pack://application:,,,/RevitGridCreationCommand;component/...` URI into
`PushButton.LargeImage`/`Image`. For this to resolve, the PNGs must be
included as WPF `Resource` items in the `.csproj` (plain image files are
**not** auto-included as `Resource` the way `.xaml` is, even with
`<UseWPF>true</UseWPF>` - they default to `None` unless listed explicitly):

```xml
<ItemGroup>
  <Resource Include="Resources\icon32.png" />
  <Resource Include="Resources\icon16.png" />
</ItemGroup>
```

The icon load is wrapped in a bare `try`/`catch` - a missing or unreadable
icon resource is cosmetic and should never block the ribbon button (and
therefore the whole add-in) from loading.

## Lazy loading - don't be fooled by "it's not in the AppDomain yet"

`Type="Command"`/`IExternalCommand` assemblies are **lazy-loaded** by Revit:
the manifest is parsed and the ribbon button created at startup, but the
actual assembly isn't loaded into the process until the button is clicked
for the first time. Checking `AppDomain.CurrentDomain.GetAssemblies()` for
`RevitGridCreationCommand` right after a fresh Revit startup will correctly
show it's *not* loaded yet - that is not a bug, and it was already
mistaken for one once during live verification. Confirm the manifest/ribbon
loaded correctly via the Revit journal (look for `API_SUCCESS { Added
Pushbutton ... }`) or by actually clicking the button, not by checking the
AppDomain before anything has invoked it.
