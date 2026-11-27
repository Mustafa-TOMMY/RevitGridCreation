# Grid Manager for Revit

[**Download the installer**](https://github.com/Mustafa-TOMMY/RevitGridCreation/releases/latest) - run `GridManagerSetup.exe` (admin rights required), then restart Revit 2025.

A Revit 2025 add-in that sets out a project's Grids (X/Y) and Levels (Z) from a single Tekla-style coordinate dialog, instead of placing and extending each one by hand.

- **Apply** reconciles the whole model to the dialog's contents: creates, repositions, or removes grids/levels to match, and re-extends them across every view so they actually intersect.
- **Create Views for Levels** generates a Floor Plan per level, with its View Range fixed so the grids are visible on it.
- Dialog settings persist with the document and the UI matches Revit's own light/dark theme.

Built with .NET 8 (WPF) against the Revit 2025 API.
