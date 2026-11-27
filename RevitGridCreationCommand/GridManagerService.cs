using Autodesk.Revit.DB;

namespace RevitGridCreationCommand
{
    /// <summary>
    /// Creates/updates Revit Grid (and optionally Level) elements from Tekla-style
    /// coordinate/label strings, matching existing elements by name/elevation so
    /// re-applying the dialog moves the existing grids instead of stacking new ones
    /// on top of the old ones.
    /// </summary>
    public static class GridManagerService
    {
        private const double DefaultHalfExtentMm = 5000.0;
        private const double LevelToleranceMm = 1.0;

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

            double zMm = input.OriginZ;
            double zFt = ToFeet(zMm);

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

                if (input.RemoveMissing)
                {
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
                }

                if (input.CreateLevels)
                {
                    var zPositionsMm = GridAxisParser.ParseAbsoluteCoordinates(input.ZCoordinates)
                                                      .Select(v => v + input.OriginZ).ToList();
                    var existingElevationsFt = new FilteredElementCollector(doc)
                        .OfClass(typeof(Level))
                        .Cast<Level>()
                        .Select(l => l.Elevation)
                        .ToList();
                    double toleranceFt = ToFeet(LevelToleranceMm);

                    foreach (var zPosMm in zPositionsMm)
                    {
                        double posFt = ToFeet(zPosMm);
                        if (existingElevationsFt.Any(e => Math.Abs(e - posFt) < toleranceFt))
                        {
                            result.LevelsSkipped++;
                            continue;
                        }

                        try
                        {
                            Level.Create(doc, posFt);
                            result.LevelsCreated++;
                            existingElevationsFt.Add(posFt);
                        }
                        catch (Exception ex)
                        {
                            result.Errors.Add($"Could not create level at {zPosMm}mm: {ex.Message}");
                        }
                    }
                }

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
                    if (existing.Location is LocationCurve locationCurve)
                        locationCurve.Curve = line;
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
