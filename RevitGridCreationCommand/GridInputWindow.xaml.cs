using System.Globalization;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;
using Wpf.Ui.Markup;

namespace RevitGridCreationCommand
{
    public partial class GridInputWindow : FluentWindow
    {
        private readonly GridExternalEventHandler _handler;
        private readonly ExternalEvent _externalEvent;
        private readonly UIApplication _uiApp;

        public GridInputWindow(Document doc, GridExternalEventHandler handler, ExternalEvent externalEvent, UIApplication uiApp)
        {
            InitializeComponent();
            _handler = handler;
            _externalEvent = externalEvent;
            _handler.OnCompleted = OnApplyCompleted;

            _uiApp = uiApp;
            ApplyRevitTheme();
            _uiApp.ThemeChanged += OnRevitThemeChanged;
            Closed += (_, _) => _uiApp.ThemeChanged -= OnRevitThemeChanged;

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

        private void OnRevitThemeChanged(object? sender, ThemeChangedEventArgs e)
        {
            if (e.ThemeChangedType == ThemeType.UITheme)
                ApplyRevitTheme();
        }

        // ControlsDictionary's constructor does a one-time, process-wide
        // DependencyProperty.OverrideMetadata call for TextBlock, which WPF only allows
        // to succeed once per process. Reopening this command's window a second time in
        // the same Revit session would otherwise try to construct a second instance and
        // crash with "PropertyMetadata is already registered" - so build exactly one and
        // reuse it. If anything else in the process (another add-in, or Revit's own WPF
        // theming) already claimed that registration before we got to it, catch that too
        // and carry on without WPF-UI's restyled standard controls: the ThemesDictionary
        // below (plain resource brushes, no metadata override) still applies the actual
        // light/dark colors either way.
        private static ControlsDictionary? _sharedControlsDictionary;
        private static bool _controlsDictionaryUnavailable;

        /// <summary>
        /// Matches the window's Fluent theme to Revit's own current UI theme, so the
        /// dialog looks native whichever one the user has chosen in Revit, instead of
        /// always rendering light regardless of Revit's theme. Backdrop is None (plain
        /// native title bar) rather than Mica/Acrylic: those require
        /// ExtendsContentIntoTitleBar, which means replacing the title bar with a custom
        /// ui:TitleBar - a bigger XAML change this doesn't need just for theme colors.
        ///
        /// ApplicationThemeManager.Apply only swaps an already-merged WPF-UI theme
        /// dictionary - it doesn't create one. A normal WPF-UI app declares that once in
        /// App.xaml; a Revit add-in has no App.xaml of its own (Revit owns
        /// Application.Current), so the ThemesDictionary/ControlsDictionary are merged
        /// directly into this window's own Resources instead, keeping the change scoped
        /// to our window rather than touching Revit's shared application resources.
        /// </summary>
        private void ApplyRevitTheme()
        {
            var theme = UIThemeManager.CurrentTheme == UITheme.Dark ? ApplicationTheme.Dark : ApplicationTheme.Light;

            var merged = Resources.MergedDictionaries;
            foreach (var old in merged.OfType<ThemesDictionary>().ToList())
                merged.Remove(old);
            merged.Insert(0, new ThemesDictionary { Theme = theme });

            if (!_controlsDictionaryUnavailable)
            {
                try
                {
                    _sharedControlsDictionary ??= new ControlsDictionary();
                    if (!merged.Contains(_sharedControlsDictionary))
                        merged.Add(_sharedControlsDictionary);
                }
                catch
                {
                    _controlsDictionaryUnavailable = true;
                }
            }

            try
            {
                ApplicationThemeManager.Apply(theme, WindowBackdropType.None, false);
            }
            catch
            {
                // Best-effort only - the ThemesDictionary above already applied the
                // actual theme colors regardless of whether this call succeeds.
            }
        }
    }
}
