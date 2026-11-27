using System.Globalization;
using Autodesk.Revit.DB;

namespace RevitGridCreationCommand
{
    public static class GridReader
    {
        public static GridSnapshot ReadExisting(Document doc)
        {
            var snapshot = new GridSnapshot();

            var xEntries = new List<(double pos, string label)>();
            var yEntries = new List<(double pos, string label)>();

            var grids = new FilteredElementCollector(doc).OfClass(typeof(Grid)).Cast<Grid>();
            foreach (var grid in grids)
            {
                if (grid.Curve is not Line line) continue;

                var p0 = line.GetEndPoint(0);
                var p1 = line.GetEndPoint(1);
                var dir = p1 - p0;
                bool vertical = Math.Abs(dir.Y) >= Math.Abs(dir.X);

                double posFt = vertical ? p0.X : p0.Y;
                double posMm = UnitUtils.ConvertFromInternalUnits(posFt, UnitTypeId.Millimeters);

                if (vertical) xEntries.Add((posMm, grid.Name));
                else yEntries.Add((posMm, grid.Name));
            }

            xEntries.Sort((a, b) => a.pos.CompareTo(b.pos));
            yEntries.Sort((a, b) => a.pos.CompareTo(b.pos));

            snapshot.XCoordinates = ToIncrementString(xEntries.Select(e => e.pos).ToList());
            snapshot.XLabels = string.Join(" ", xEntries.Select(e => e.label));
            snapshot.YCoordinates = ToIncrementString(yEntries.Select(e => e.pos).ToList());
            snapshot.YLabels = string.Join(" ", yEntries.Select(e => e.label));

            var levelElevationsMm = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .Select(l => UnitUtils.ConvertFromInternalUnits(l.Elevation, UnitTypeId.Millimeters))
                .OrderBy(v => v)
                .ToList();
            snapshot.ZCoordinates = string.Join(" ", levelElevationsMm.Select(Fmt));
            // Z labels are intentionally left blank here: Revit's own default level names
            // ("Level 1", "Level 2"...) contain spaces, which would corrupt the whitespace-
            // tokenized label format on round-trip. Z labels only come from what the user
            // explicitly types (or from GridSettingsStorage once they've done so).

            return snapshot;
        }

        private static string ToIncrementString(List<double> positions)
        {
            if (positions.Count == 0) return "";
            var tokens = new List<string> { Fmt(positions[0]) };
            for (int i = 1; i < positions.Count; i++)
                tokens.Add(Fmt(positions[i] - positions[i - 1]));
            return string.Join(" ", tokens);
        }

        private static string Fmt(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
