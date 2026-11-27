using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitGridCreationCommand
{
    [Transaction(TransactionMode.Manual)]
    public class MainClass : IExternalCommand
    {
        private static GridInputWindow? _window;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                if (_window != null)
                {
                    _window.Activate();
                    return Result.Succeeded;
                }

                var uiApp = commandData.Application;
                var uiDoc = uiApp.ActiveUIDocument;
                var doc = uiDoc.Document;

                var handler = new GridExternalEventHandler();
                var externalEvent = ExternalEvent.Create(handler);

                _window = new GridInputWindow(doc, handler, externalEvent, uiApp);
                _window.Closed += (_, _) => _window = null;
                _window.Show();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
