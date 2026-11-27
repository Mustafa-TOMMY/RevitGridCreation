using System.Globalization;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitGridCreationCommand
{
    public partial class GridInputWindow : Window
    {
        private readonly Document _doc;

        public GridInputWindow(Document doc)
        {
            InitializeComponent();
            _doc = doc;
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            try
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

                var result = GridManagerService.Apply(_doc, input);
                StatusText.Text = result.Summarize();
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Grid Manager", $"Failed to apply changes:\n{ex.Message}");
            }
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
