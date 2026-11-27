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

                CreateLevels = CreateLevelsBox.IsChecked == true,
                ZCoordinates = ZCoordinatesBox.Text,

                OriginX = ParseMm(OriginXBox.Text),
                OriginY = ParseMm(OriginYBox.Text),
                OriginZ = ParseMm(OriginZBox.Text),

                RemoveMissing = RemoveMissingBox.IsChecked == true,
            };

            StatusText.Text = "Applying...";
            _handler.PendingApplyInput = input;
            _externalEvent.Raise();
        }

        private void OnApplyCompleted(string message, bool isError)
        {
            // GridExternalEventHandler.Execute runs on Revit's UI thread, the same
            // thread this modeless window lives on, so no dispatcher hop is needed.
            StatusText.Text = isError ? $"Error: {message}" : message;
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
    }
}
