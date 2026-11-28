using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace HmiTemplates.Gallery
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        private readonly ObservableCollection<AlarmItem> _alarms = new ObservableCollection<AlarmItem>
        {
            new AlarmItem { Code = "A001", Message = "Tank level high" },
            new AlarmItem { Code = "A014", Message = "Motor overload" }
        };
        private int _tick;

        public MainWindow()
        {
            InitializeComponent();

            History.ItemsSource = _alarms;
            UserAlarms.ItemsSource = _alarms;
            Recipe.ItemsSource = new[]
            {
                new RecipeItem { Name = "Water", Value = "120", Unit = "L" },
                new RecipeItem { Name = "Mix time", Value = "45", Unit = "s" },
                new RecipeItem { Name = "Temperature", Value = "65", Unit = "°C" }
            };

            // Placeholder pictures. Replace these with your own images.
            var off = Swatch(Brushes.Gray);
            var on = Swatch(Brushes.SeaGreen);
            Part1.OffImage = off;
            Part1.OnImage = on;
            Part2.Images = new[] { off, on, Swatch(Brushes.Orange) };
            Part3.Source = Swatch(Brushes.SteelBlue);

            // One handler receives every switch on the window.
            AddHandler(HmiButton.ActionRequestedEvent, new EventHandler<HmiActionEventArgs>(OnHmiAction));

            ThemeBox.ItemsSource = new[] { "Classic3D", "ModernFlat", "Dark", "HighPerformance" };
            ThemeBox.SelectedIndex = 0;

            _timer.Tick += (s, e) => Step();
            _timer.Start();
            Step();
        }

        private static ImageSource Swatch(Brush brush)
        {
            var drawing = new GeometryDrawing(brush, null, Geometry.Parse("M0,0 H60 V60 H0 Z M30,10 L50,48 H10 Z"));
            var image = new DrawingImage(drawing);
            image.Freeze();
            return image;
        }

        private void OnThemeChanged(object sender, SelectionChangedEventArgs e)
        {
            var uri = new Uri($"/HmiTemplates.Controls;component/Themes/Theme.{ThemeBox.SelectedItem}.xaml", UriKind.Relative);
            Application.Current.Resources.MergedDictionaries[0] = new ResourceDictionary { Source = uri };
        }

        private void OnHmiAction(object sender, HmiActionEventArgs e)
        {
            LastAction.Text = $"Last action: {e.Action} ({e.Parameter})";
            if (e.OriginalSource == AckButton)
                foreach (var alarm in _alarms) alarm.Status = "Acknowledged";
            if (e.OriginalSource == ResetButton) _alarms.Clear();
            if (e.OriginalSource == AckButton || e.OriginalSource == ResetButton)
            {
                Status.State = _alarms.Count > 0 ? AlarmState.Acknowledged : AlarmState.Normal;
                Banner.IsOn = false;
                Banner.Message = _alarms.Count > 0 ? "Alarms acknowledged" : "No active alarm";
                Beacon.IsOn = false;
            }
        }

        private void Step()
        {
            if (_tick == 0)
            {
                Status.State = AlarmState.Active;
                Banner.IsOn = true;
                Banner.Message = "A014  Motor overload";
                Beacon.IsOn = true;
            }
            else if (Simulate.IsChecked != true) return;

            _tick++;
            bool on = _tick % 8 < 5;
            double level = 50 + 35 * Math.Sin(_tick / 5.0);

            Lamp1.IsOn = Led.IsOn = BitText.IsOn = Part1.IsOn = on;
            Motor.IsOn = Pump1.IsOn = Valve1.IsOn = Cyl.IsOn = Pipe.IsOn = Belt.IsOn = on;
            Lamp2.State = WordText.Index = _tick / 3 % 4;
            Part2.Index = _tick / 3 % 3;
            Tower.GreenOn = on;
            Tower.AmberOn = !on;
            Tower.RedOn = Beacon.IsOn;
            Number.Value = 20 + level / 2;
            Tank.Value = M1.Value = M2.Value = M3.Value = M4.Value = level;
            Gauge1.Value = level / 10;
            Trend.AddPoint(level);
        }
    }
}
