namespace RevitGridCreationCommand
{
    /// <summary>
    /// Raw values as typed into the popup, in millimeters (matching the Tekla-style dialog).
    /// </summary>
    public class GridInputData
    {
        public string XCoordinates { get; set; } = "";
        public string XLabels { get; set; } = "";
        public double XExtendBelow { get; set; }
        public double XExtendAbove { get; set; }

        public string YCoordinates { get; set; } = "";
        public string YLabels { get; set; } = "";
        public double YExtendLeft { get; set; }
        public double YExtendRight { get; set; }

        public bool CreateLevels { get; set; }
        public string ZCoordinates { get; set; } = "";

        public double OriginX { get; set; }
        public double OriginY { get; set; }
        public double OriginZ { get; set; }

        public bool RemoveMissing { get; set; }
    }
}
