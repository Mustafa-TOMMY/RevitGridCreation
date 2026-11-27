namespace RevitGridCreationCommand
{
    /// <summary>
    /// Existing grid/level state read back from the model, formatted the same way
    /// the popup's text boxes expect it, so the dialog opens pre-filled with the
    /// real project instead of sample Tekla numbers.
    /// </summary>
    public class GridSnapshot
    {
        public string XCoordinates { get; set; } = "";
        public string XLabels { get; set; } = "";
        public string YCoordinates { get; set; } = "";
        public string YLabels { get; set; } = "";
        public string ZCoordinates { get; set; } = "";
        public string ZLabels { get; set; } = "";
    }
}
