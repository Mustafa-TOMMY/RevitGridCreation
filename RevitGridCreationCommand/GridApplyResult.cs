namespace RevitGridCreationCommand
{
    public class GridApplyResult
    {
        public int GridsCreated { get; set; }
        public int GridsUpdated { get; set; }
        public int GridsKept { get; set; }
        public int GridsDeleted { get; set; }
        public int LevelsCreated { get; set; }
        public int LevelsSkipped { get; set; }
        public int LevelsDeleted { get; set; }
        public List<string> Errors { get; } = new();

        public string Summarize()
        {
            var lines = new List<string>
            {
                $"Grids created: {GridsCreated}",
                $"Grids repositioned: {GridsUpdated}",
                $"Grids already correct (kept): {GridsKept}",
                $"Grids deleted: {GridsDeleted}",
                $"Levels created: {LevelsCreated}",
                $"Levels already present (kept): {LevelsSkipped}",
                $"Levels deleted: {LevelsDeleted}",
            };
            if (Errors.Count > 0)
            {
                lines.Add("");
                lines.Add("Errors:");
                lines.AddRange(Errors);
            }
            return string.Join(Environment.NewLine, lines);
        }
    }
}
