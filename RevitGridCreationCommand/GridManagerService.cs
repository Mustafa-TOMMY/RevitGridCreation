using Autodesk.Revit.DB;

namespace RevitGridCreationCommand
{
    /// <summary>
    /// Creates/updates/removes Revit Grid and Level elements from Tekla-style
    /// coordinate/label strings, matching existing elements by name (grids) or
    /// elevation (levels) so re-applying the dialog always reconciles the model
    /// to exactly the list typed in - moving existing grids instead of stacking
    /// new ones on top, and deleting ones no longer listed.
    /// </summary>
    public static class GridManagerService
    {
        private const double DefaultHalfExtentMm = 5000.0;
        private const double LevelToleranceMm = 1.0;

        private const double ViewRangeMarginMm = 300.0;

        /// <summary>
        /// Creates a Floor Plan view for every Level that doesn't already have one,
        /// so levels created by Apply can be navigated to from the Project Browser.
        /// Also widens every level plan's View Range so it actually includes the grids'
        /// Z: grids are flat at a single elevation (usually 0), but a plan view's default
        /// View Range only brackets its own level's elevation, so any level that isn't at
        /// that same Z shows a completely empty plan otherwise.
        /// </summary>
        public static string CreateLevelViews(Document doc)
        {
            var floorPlanType = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewFamilyType))
                .Cast<ViewFamilyType>()
                .FirstOrDefault(vft => vft.ViewFamily == ViewFamily.FloorPlan);

            if (floorPlanType == null)
                return "No Floor Plan view type is available in this project/template.";

            var levelsWithViews = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewPlan))
                .Cast<ViewPlan>()
                .Where(v => !v.IsTemplate && v.ViewType == ViewType.FloorPlan && v.GenLevel != null)
                .ToDictionary(v => v.GenLevel.Id, v => v);

            var levels = new FilteredElementCollector(doc).OfClass(typeof(Level)).Cast<Level>()
                                                            .OrderBy(l => l.Elevation).ToList();

            double gridZFt = new FilteredElementCollector(doc).OfClass(typeof(Grid)).Cast<Grid>()
                .Select(g => g.Curve as Line)
                .FirstOrDefault(line => line != null)
                ?.GetEndPoint(0).Z ?? 0.0;
            double marginFt = ToFeet(ViewRangeMarginMm);

            int created = 0, skipped = 0, rangeFixed = 0;
            var errors = new List<string>();

            using (var t = new Transaction(doc, "Create Floor Plan Views for Levels"))
            {
                t.Start();
                foreach (var level in levels)
                {
                    ViewPlan view;
                    if (levelsWithViews.TryGetValue(level.Id, out var existingView))
                    {
                        view = existingView;
                        skipped++;
                    }
                    else
                    {
                        try
                        {
                            view = ViewPlan.Create(doc, floorPlanType.Id, level.Id);
                            created++;
                        }
                        catch (Exception ex)
                        {
                            errors.Add($"Level '{level.Name}': {ex.Message}");
                            continue;
                        }
                    }

                    try
                    {
                        if (EnsureViewRangeIncludes(view, gridZFt, marginFt))
                            rangeFixed++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"View range for '{level.Name}': {ex.Message}");
                    }
                }
                t.Commit();
            }

            var lines = new List<string>
            {
                $"Floor plan views created: {created}",
                $"Levels that already had a view (skipped): {skipped}",
                $"View ranges widened to show the grids: {rangeFixed}",
            };
            if (errors.Count > 0)
            {
                lines.Add("");
                lines.Add("Errors:");
                lines.AddRange(errors);
            }
            return string.Join(Environment.NewLine, lines);
        }

        /// <summary>
        /// Widens a plan view's View Range (Bottom Clip + View Depth, and Top Clip) just
        /// enough that its absolute window brackets zFt +/- marginFt, leaving it untouched
        /// if it already does. Returns whether it changed anything.
        /// </summary>
        private static bool EnsureViewRangeIncludes(ViewPlan view, double zFt, double marginFt)
        {
            var vr = view.GetViewRange();
            bool changed = false;

            var bottomLevelId = vr.GetLevelId(PlanViewPlane.BottomClipPlane);
            if (bottomLevelId != ElementId.InvalidElementId && view.Document.GetElement(bottomLevelId) is Level bottomLevel)
            {
                double currentAbsBottom = bottomLevel.Elevation + vr.GetOffset(PlanViewPlane.BottomClipPlane);
                double desiredAbsBottom = zFt - marginFt;
                if (currentAbsBottom > desiredAbsBottom)
                {
                    double newOffset = desiredAbsBottom - bottomLevel.Elevation;
                    vr.SetOffset(PlanViewPlane.BottomClipPlane, newOffset);
                    vr.SetOffset(PlanViewPlane.ViewDepthPlane, newOffset);
                    changed = true;
                }
            }

            var topLevelId = vr.GetLevelId(PlanViewPlane.TopClipPlane);
            if (topLevelId != ElementId.InvalidElementId && view.Document.GetElement(topLevelId) is Level topLevel)
            {
                double currentAbsTop = topLevel.Elevation + vr.GetOffset(PlanViewPlane.TopClipPlane);
                double desiredAbsTop = zFt + marginFt;
                if (currentAbsTop < desiredAbsTop)
                {
                    vr.SetOffset(PlanViewPlane.TopClipPlane, desiredAbsTop - topLevel.Elevation);
                    changed = true;
                }
            }

            if (changed) view.SetViewRange(vr);
            return changed;
        }

        public static GridApplyResult Apply(Document doc, GridInputData input)
        {
            var result = new GridApplyResult();

            var xPositionsMm = GridAxisParser.ParseCumulativeCoordinates(input.XCoordinates)
                                              .Select(v => v + input.OriginX).ToList();
            var yPositionsMm = GridAxisParser.ParseCumulativeCoordinates(input.YCoordinates)
                                              .Select(v => v + input.OriginY).ToList();
            var xLabels = GridAxisParser.ParseLabels(input.XLabels, xPositionsMm.Count, numeric: true);
            var yLabels = GridAxisParser.ParseLabels(input.YLabels, yPositionsMm.Count, numeric: false);

            var (yMin, yMax) = ComputeRange(yPositionsMm);
            var (xMin, xMax) = ComputeRange(xPositionsMm);

            double zFt = ToFeet(input.OriginZ);

            using var t = new Transaction(doc, "Create/Update Grids");
            t.Start();
            try
            {
                var existingGrids = new FilteredElementCollector(doc)
                    .OfClass(typeof(Grid))
                    .Cast<Grid>()
                    .ToDictionary(g => g.Name, g => g);

                var usedNames = new HashSet<string>();

                double yStart = yMin - input.XExtendBelow;
                double yEnd = yMax + input.XExtendAbove;
                for (int i = 0; i < xPositionsMm.Count; i++)
                {
                    var p1 = new XYZ(ToFeet(xPositionsMm[i]), ToFeet(yStart), zFt);
                    var p2 = new XYZ(ToFeet(xPositionsMm[i]), ToFeet(yEnd), zFt);
                    if (p1.DistanceTo(p2) < 0.01) continue; // degenerate, skip
                    CreateOrUpdateGrid(doc, xLabels[i], Line.CreateBound(p1, p2), existingGrids, usedNames, result);
                }

                double xStart = xMin - input.YExtendLeft;
                double xEnd = xMax + input.YExtendRight;
                for (int j = 0; j < yPositionsMm.Count; j++)
                {
                    var p1 = new XYZ(ToFeet(xStart), ToFeet(yPositionsMm[j]), zFt);
                    var p2 = new XYZ(ToFeet(xEnd), ToFeet(yPositionsMm[j]), zFt);
                    if (p1.DistanceTo(p2) < 0.01) continue;
                    CreateOrUpdateGrid(doc, yLabels[j], Line.CreateBound(p1, p2), existingGrids, usedNames, result);
                }

                foreach (var kvp in existingGrids)
                {
                    if (usedNames.Contains(kvp.Key)) continue;
                    try
                    {
                        doc.Delete(kvp.Value.Id);
                        result.GridsDeleted++;
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add($"Could not delete grid '{kvp.Key}': {ex.Message}");
                    }
                }

                var zPositionsMm = GridAxisParser.ParseAbsoluteCoordinates(input.ZCoordinates)
                                                  .Select(v => v + input.OriginZ).ToList();
                bool hasZLabels = !string.IsNullOrWhiteSpace(input.ZLabels);
                var zLabels = hasZLabels
                    ? GridAxisParser.ParseLabels(input.ZLabels, zPositionsMm.Count, numeric: true)
                    : new List<string>();

                var existingLevels = new FilteredElementCollector(doc)
                    .OfClass(typeof(Level))
                    .Cast<Level>()
                    .ToList();
                var keptLevelIds = new HashSet<ElementId>();
                double toleranceFt = ToFeet(LevelToleranceMm);

                for (int k = 0; k < zPositionsMm.Count; k++)
                {
                    double posFt = ToFeet(zPositionsMm[k]);
                    string? label = hasZLabels ? zLabels[k] : null;

                    var match = existingLevels.FirstOrDefault(l => !keptLevelIds.Contains(l.Id) &&
                                                                     Math.Abs(l.Elevation - posFt) < toleranceFt);
                    if (match != null)
                    {
                        keptLevelIds.Add(match.Id);
                        result.LevelsSkipped++;
                        if (!string.IsNullOrWhiteSpace(label) && match.Name != label)
                        {
                            try { match.Name = label; }
                            catch (Exception ex) { result.Errors.Add($"Could not rename level to '{label}': {ex.Message}"); }
                        }
                        continue;
                    }

                    try
                    {
                        var newLevel = Level.Create(doc, posFt);
                        result.LevelsCreated++;
                        if (!string.IsNullOrWhiteSpace(label))
                        {
                            try { newLevel.Name = label; }
                            catch (Exception ex) { result.Errors.Add($"Could not name level '{label}': {ex.Message}"); }
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add($"Could not create level at {zPositionsMm[k]}mm: {ex.Message}");
                    }
                }

                foreach (var level in existingLevels)
                {
                    if (keptLevelIds.Contains(level.Id)) continue;
                    try
                    {
                        doc.Delete(level.Id);
                        result.LevelsDeleted++;
                    }
                    catch (Exception ex)
                    {
                        result.Errors.Add($"Could not delete level '{level.Name}': {ex.Message}");
                    }
                }

                if (zPositionsMm.Count > 0)
                {
                    double zLowFt = ToFeet(zPositionsMm.Min() - input.XExtendBelow);
                    double zHighFt = ToFeet(zPositionsMm.Max() + input.XExtendAbove);
                    var allGrids = new FilteredElementCollector(doc).OfClass(typeof(Grid)).Cast<Grid>().ToList();
                    ReconcileVerticalExtents(doc, allGrids, zLowFt, zHighFt, result);

                    var allLevels = new FilteredElementCollector(doc).OfClass(typeof(Level)).Cast<Level>().ToList();
                    ReconcileLevelHorizontalExtents(doc, allLevels, ToFeet(xStart), ToFeet(xEnd), ToFeet(yStart), ToFeet(yEnd));
                }

                GridSettingsStorage.Save(doc, input);

                t.Commit();
            }
            catch
            {
                if (t.HasStarted() && !t.HasEnded())
                    t.RollBack();
                throw;
            }

            return result;
        }

        /// <summary>
        /// Grid has no public setter for its 3D curve: Grid.Curve is get-only, Grid.Location
        /// is a plain Location (not a LocationCurve, since the multi-segment grid API change),
        /// and SetCurveInView only accepts curves coincident with the grid's existing infinite
        /// line (it re-extends a grid, it cannot move one sideways). So a grid whose position
        /// actually changed is deleted and recreated under the same name; one already at the
        /// right place/length is left untouched.
        /// </summary>
        private static void CreateOrUpdateGrid(
            Document doc,
            string name,
            Line line,
            Dictionary<string, Grid> existingGrids,
            HashSet<string> usedNames,
            GridApplyResult result)
        {
            usedNames.Add(name);
            try
            {
                if (existingGrids.TryGetValue(name, out var existing))
                {
                    if (existing.Curve is Line existingLine && LinesMatch(existingLine, line))
                    {
                        result.GridsKept++;
                        return;
                    }

                    doc.Delete(existing.Id);
                    var recreated = Grid.Create(doc, line);
                    recreated.Name = name;
                    existingGrids[name] = recreated;
                    result.GridsUpdated++;
                }
                else
                {
                    var grid = Grid.Create(doc, line);
                    grid.Name = name;
                    existingGrids[name] = grid;
                    result.GridsCreated++;
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Grid '{name}': {ex.Message}");
            }
        }

        /// <summary>
        /// A Grid has no inherent vertical (Z) extent - it's a flat X/Y datum. In Elevation
        /// and Section views Revit shows it as a tall vertical line anyway, but the height of
        /// that line is a per-view "ViewSpecific" override that defaults to a generic +/-15ft
        /// around Z=0 at creation time, unrelated to the project's levels. This sets that
        /// override, in every Elevation/Section view, to span from below the lowest level to
        /// above the highest one (using the X row's Below/Above extension as the vertical
        /// margin) so grids visually intersect every level, matching the Tekla-style look.
        /// Revit requires the override curve's X/Y to match its own existing reference point
        /// for that grid+view (not just any point on the grid's infinite line), so the current
        /// curve is read first and only its Z is replaced.
        /// </summary>
        private static void ReconcileVerticalExtents(
            Document doc,
            List<Grid> allGrids,
            double zLowFt,
            double zHighFt,
            GridApplyResult result)
        {
            var views = new FilteredElementCollector(doc)
                .OfClass(typeof(View))
                .Cast<View>()
                .Where(v => !v.IsTemplate && (v.ViewType == ViewType.Elevation || v.ViewType == ViewType.Section))
                .ToList();

            foreach (var view in views)
            {
                foreach (var grid in allGrids)
                {
                    try
                    {
                        if (!grid.CanBeVisibleInView(view)) continue;
                        var curves = grid.GetCurvesInView(DatumExtentType.ViewSpecific, view);
                        if (curves.Count == 0 || curves[0] is not Line anchor) continue;

                        var a = anchor.GetEndPoint(0);
                        var newLine = Line.CreateBound(new XYZ(a.X, a.Y, zLowFt), new XYZ(a.X, a.Y, zHighFt));
                        grid.SetCurveInView(DatumExtentType.ViewSpecific, view, newLine);
                    }
                    catch
                    {
                        // Not every grid/view combination supports a vertical override - skip it.
                    }
                }
            }
        }

        /// <summary>
        /// Mirrors ReconcileVerticalExtents for Levels: a Level's per-view 2D line defaults
        /// to a generic +/-50ft stub at creation, unrelated to the grid layout, which is why
        /// level lines didn't reach across to the grids. Here the override's two endpoints
        /// differ along whichever world axis is that view's horizontal screen direction (X
        /// for North/South-facing views, Y for East/West-facing ones, detected from the
        /// existing curve rather than assumed); that axis is set to the grids' X or Y range
        /// (plus the same Below/Left and Above/Right extensions already used for grid
        /// length), so the level visibly crosses every grid. Views whose horizontal axis is
        /// a diagonal mix of X and Y (rotated sections) are left alone.
        /// </summary>
        private static void ReconcileLevelHorizontalExtents(
            Document doc,
            List<Level> allLevels,
            double xLowFt,
            double xHighFt,
            double yLowFt,
            double yHighFt)
        {
            var views = new FilteredElementCollector(doc)
                .OfClass(typeof(View))
                .Cast<View>()
                .Where(v => !v.IsTemplate && (v.ViewType == ViewType.Elevation || v.ViewType == ViewType.Section))
                .ToList();

            foreach (var view in views)
            {
                foreach (var level in allLevels)
                {
                    try
                    {
                        if (!level.CanBeVisibleInView(view)) continue;
                        var curves = level.GetCurvesInView(DatumExtentType.ViewSpecific, view);
                        if (curves.Count == 0 || curves[0] is not Line anchor) continue;

                        var p0 = anchor.GetEndPoint(0);
                        var p1 = anchor.GetEndPoint(1);
                        bool xVaries = Math.Abs(p1.X - p0.X) > 0.01;
                        bool yVaries = Math.Abs(p1.Y - p0.Y) > 0.01;

                        XYZ newP0, newP1;
                        if (xVaries && !yVaries)
                        {
                            bool ascending = p1.X >= p0.X;
                            newP0 = new XYZ(ascending ? xLowFt : xHighFt, p0.Y, p0.Z);
                            newP1 = new XYZ(ascending ? xHighFt : xLowFt, p1.Y, p1.Z);
                        }
                        else if (yVaries && !xVaries)
                        {
                            bool ascending = p1.Y >= p0.Y;
                            newP0 = new XYZ(p0.X, ascending ? yLowFt : yHighFt, p0.Z);
                            newP1 = new XYZ(p1.X, ascending ? yHighFt : yLowFt, p1.Z);
                        }
                        else
                        {
                            continue; // rotated/diagonal view - not handled
                        }

                        if (newP0.DistanceTo(newP1) < 0.01) continue;
                        level.SetCurveInView(DatumExtentType.ViewSpecific, view, Line.CreateBound(newP0, newP1));
                    }
                    catch
                    {
                        // Not every level/view combination supports a horizontal override - skip it.
                    }
                }
            }
        }

        private const double PositionToleranceFt = 0.001; // ~0.3mm

        private static bool LinesMatch(Line a, Line b) =>
            a.GetEndPoint(0).IsAlmostEqualTo(b.GetEndPoint(0), PositionToleranceFt) &&
            a.GetEndPoint(1).IsAlmostEqualTo(b.GetEndPoint(1), PositionToleranceFt);

        private static (double min, double max) ComputeRange(List<double> values)
        {
            if (values.Count == 0) return (-DefaultHalfExtentMm, DefaultHalfExtentMm);
            if (values.Count == 1) return (values[0] - DefaultHalfExtentMm, values[0] + DefaultHalfExtentMm);
            return (values.Min(), values.Max());
        }

        private static double ToFeet(double millimeters) =>
            UnitUtils.ConvertToInternalUnits(millimeters, UnitTypeId.Millimeters);
    }
}
