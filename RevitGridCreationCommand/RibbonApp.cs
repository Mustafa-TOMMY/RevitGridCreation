using System.Reflection;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;

namespace RevitGridCreationCommand
{
    /// <summary>
    /// Gives Grid Manager its own ribbon button (Add-Ins tab) instead of leaving it
    /// nested under the generic "External Tools" dropdown, which is where Revit puts
    /// a bare Type="Command" add-in with no application of its own.
    /// </summary>
    public class RibbonApp : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            RibbonPanel panel = application.CreateRibbonPanel("Grid Manager");

            string assemblyPath = Assembly.GetExecutingAssembly().Location;
            var buttonData = new PushButtonData(
                "GridManagerButton",
                "Grid\nManager",
                assemblyPath,
                "RevitGridCreationCommand.MainClass")
            {
                ToolTip = "Create or update project Grids (X/Y) and Levels (Z) from a Tekla-style coordinate dialog.",
            };

            if (panel.AddItem(buttonData) is PushButton button)
            {
                TrySetIcon(button);
            }

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application) => Result.Succeeded;

        private static void TrySetIcon(PushButton button)
        {
            // Cosmetic only - a missing/unreadable icon resource should never block startup.
            try
            {
                button.LargeImage = new BitmapImage(new Uri(
                    "pack://application:,,,/RevitGridCreationCommand;component/Resources/icon32.png"));
                button.Image = new BitmapImage(new Uri(
                    "pack://application:,,,/RevitGridCreationCommand;component/Resources/icon16.png"));
            }
            catch
            {
                // ignored
            }
        }
    }
}
