namespace RevitGridCreationCommand
{
    public class GridApplyResult
    {
        public int GridsCreated { get; set; }
        public int GridsUpdated { get; set; }
        public int GridsDeleted { get; set; }
        public int LevelsCreated { get; set; }
        public int LevelsSkipped { get; set; }
        public List<string> Errors { get; } = new();

        public string Summarize()
        {
            var lines = new List<string>
            {
                $"Grids created: {GridsCreated}",
                $"Grids updated: {GridsUpdated}",
                $"Grids deleted: {GridsDeleted}",
            };
            if (LevelsCreated > 0 || LevelsSkipped > 0)
            {
                lines.Add($"Levels created: {LevelsCreated}");
                lines.Add($"Levels already present (skipped): {LevelsSkipped}");
            }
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
