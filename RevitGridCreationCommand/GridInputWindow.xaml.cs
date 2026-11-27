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

            ApplyRevitTheme();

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

        private const string ThemeDictionaryMarker = "/Themes/";

        /// <summary>
        /// Matches the window's colors to Revit's own current UI theme by swapping in
        /// Themes/DarkTheme.xaml or Themes/LightTheme.xaml - plain SolidColorBrush
        /// resources we define ourselves (see those files), not a third-party library.
        /// Applied once, when the window opens - there is deliberately no live
        /// UIApplication.ThemeChanged subscription: that requires holding onto the
        /// UIApplication captured in MainClass.Execute() and calling back into it much
        /// later (e.g. from this window's own Closed handler, well outside any valid
        /// Revit API command/event context), which crashed Revit outright the moment the
        /// user clicked Close - confirmed via the Revit journal, which showed an
        /// unhandled CLR exception (0xe0434352) immediately after the Close button's
        /// Closed handler ran the ThemeChanged -= unsubscribe. If Revit's theme changes
        /// while this dialog is open, closing and reopening it picks up the new theme.
        ///
        /// An earlier version used WPF-UI for colors too, but its control-restyling and
        /// custom title bar both do one-time, process-wide DependencyProperty
        /// registrations that can only ever succeed once per Revit session; reopening
        /// this command's window a second time, or anything else in the process claiming
        /// the same registration first, crashed either the window or (once, during
        /// testing) Revit itself. This approach only merges resource dictionaries, which
        /// is safe to repeat freely.
        /// </summary>
        private void ApplyRevitTheme()
        {
            bool dark = UIThemeManager.CurrentTheme == UITheme.Dark;
            var uri = new Uri(dark
                ? "pack://application:,,,/RevitGridCreationCommand;component/Themes/DarkTheme.xaml"
                : "pack://application:,,,/RevitGridCreationCommand;component/Themes/LightTheme.xaml");

            var merged = Resources.MergedDictionaries;
            for (int i = merged.Count - 1; i >= 0; i--)
                if (merged[i].Source != null && merged[i].Source.OriginalString.Contains(ThemeDictionaryMarker))
                    merged.RemoveAt(i);

            merged.Add(new ResourceDictionary { Source = uri });
        }
    }
}
