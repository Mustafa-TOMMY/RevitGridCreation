using Autodesk.Revit.UI;

namespace RevitGridCreationCommand
{
    /// <summary>
    /// Runs grid/level updates on Revit's API thread on request from the modeless
    /// GridInputWindow, which cannot touch the document directly.
    /// </summary>
    public class GridExternalEventHandler : IExternalEventHandler
    {
        public GridInputData? PendingApplyInput { get; set; }
        public bool PendingCreateLevelViews { get; set; }
        public Action<string, bool>? OnCompleted { get; set; }

        public void Execute(UIApplication app)
        {
            var doc = app.ActiveUIDocument?.Document;
            if (doc == null)
            {
                OnCompleted?.Invoke("No active document.", true);
                return;
            }

            if (PendingCreateLevelViews)
            {
                PendingCreateLevelViews = false;
                try
                {
                    var summary = GridManagerService.CreateLevelViews(doc);
                    OnCompleted?.Invoke(summary, false);
                }
                catch (Exception ex)
                {
                    OnCompleted?.Invoke(ex.Message, true);
                }
                return;
            }

            var input = PendingApplyInput;
            PendingApplyInput = null;
            if (input == null) return;

            try
            {
                var result = GridManagerService.Apply(doc, input);
                OnCompleted?.Invoke(result.Summarize(), false);
            }
            catch (Exception ex)
            {
                OnCompleted?.Invoke(ex.Message, true);
            }
        }

        public string GetName() => "Grid Manager - Apply";
    }
}
