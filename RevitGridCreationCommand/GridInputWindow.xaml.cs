using System.Globalization;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitGridCreationCommand
{
    public partial class GridInputWindow : Window
    {
        private readonly GridExternalEventHandler _handler;
        private readonly ExternalEvent _externalEvent;

        public GridInputWindow(Document doc, GridExternalEventHandler handler, ExternalEvent externalEvent)
        {
            InitializeComponent();
            _handler = handler;
            _externalEvent = externalEvent;
            _handler.OnCompleted = OnApplyCompleted;

            var stored = GridSettingsStorage.Load(doc);
            if (stored != null)
            {
                // Origin and the extensions have no property on a Grid/Level to read back
                // from geometry - they only exist as what was last typed here - so once a
                // previous Apply has saved them, trust that over re-deriving from the model.
                XCoordinatesBox.Text = stored.XCoordinates;
                XLabelsBox.Text = stored.XLabels;
                XExtendBelowBox.Text = FormatMm(stored.XExtendBelow);
                XExtendAboveBox.Text = FormatMm(stored.XExtendAbove);
                YCoordinatesBox.Text = stored.YCoordinates;
                YLabelsBox.Text = stored.YLabels;
                YExtendLeftBox.Text = FormatMm(stored.YExtendLeft);
                YExtendRightBox.Text = FormatMm(stored.YExtendRight);
                ZCoordinatesBox.Text = stored.ZCoordinates;
                ZLabelsBox.Text = stored.ZLabels;
                OriginXBox.Text = FormatMm(stored.OriginX);
                OriginYBox.Text = FormatMm(stored.OriginY);
                OriginZBox.Text = FormatMm(stored.OriginZ);
            }
            else
            {
                // First time this tool has touched the document - best effort from geometry.
                var snapshot = GridReader.ReadExisting(doc);
                if (!string.IsNullOrWhiteSpace(snapshot.XCoordinates))
                {
                    XCoordinatesBox.Text = snapshot.XCoordinates;
                    XLabelsBox.Text = snapshot.XLabels;
                }
                if (!string.IsNullOrWhiteSpace(snapshot.YCoordinates))
                {
                    YCoordinatesBox.Text = snapshot.YCoordinates;
                    YLabelsBox.Text = snapshot.YLabels;
                }
                if (!string.IsNullOrWhiteSpace(snapshot.ZCoordinates))
                {
                    ZCoordinatesBox.Text = snapshot.ZCoordinates;
                }
            }
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            var input = new GridInputData
            {
                XCoordinates = XCoordinatesBox.Text,
                XLabels = XLabelsBox.Text,
                XExtendBelow = ParseMm(XExtendBelowBox.Text),
                XExtendAbove = ParseMm(XExtendAboveBox.Text),

                YCoordinates = YCoordinatesBox.Text,
                YLabels = YLabelsBox.Text,
                YExtendLeft = ParseMm(YExtendLeftBox.Text),
                YExtendRight = ParseMm(YExtendRightBox.Text),

                ZCoordinates = ZCoordinatesBox.Text,
                ZLabels = ZLabelsBox.Text,

                OriginX = ParseMm(OriginXBox.Text),
                OriginY = ParseMm(OriginYBox.Text),
                OriginZ = ParseMm(OriginZBox.Text),
            };

            StatusText.Text = "";
            _handler.PendingApplyInput = input;
            _externalEvent.Raise();
        }

        private void CreateViewsButton_Click(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "";
            _handler.PendingCreateLevelViews = true;
            _externalEvent.Raise();
        }

        private void OnApplyCompleted(string message, bool isError)
        {
            // GridExternalEventHandler.Execute runs on Revit's UI thread, the same
            // thread this modeless window lives on, so no dispatcher hop is needed.
            // Only surface errors here - the created/updated/deleted counts aren't
            // something the user needs to see on every Apply.
            StatusText.Text = isError ? $"Error: {message}" : "";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private static double ParseMm(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0.0;
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : 0.0;
        }

        private static string FormatMm(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
