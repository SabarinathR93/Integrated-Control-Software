using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace HmiTemplates
{
    public class NumericDisplay : HmiRangeControl { }

    /// <summary>Type a number, press Enter to write it (limited to Minimum..Maximum). Esc cancels.</summary>
    [TemplatePart(Name = "PART_Input", Type = typeof(TextBox))]
    public class NumericInput : HmiRangeControl
    {
        private TextBox _box;

        public event EventHandler ValueCommitted;

        public override void OnApplyTemplate()
        {
            if (_box != null) { _box.PreviewKeyDown -= OnKey; _box.LostKeyboardFocus -= OnLostFocus; }
            base.OnApplyTemplate();
            _box = GetTemplateChild("PART_Input") as TextBox;
            if (_box == null) return;
            _box.PreviewKeyDown += OnKey;
            _box.LostKeyboardFocus += OnLostFocus;
            ShowValue();
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            // Do not overwrite what the operator is typing when the PLC value changes.
            if ((e.Property == ValueProperty || e.Property == FormatProperty) && _box != null && !_box.IsKeyboardFocused)
                ShowValue();
        }

        private void ShowValue() => _box.Text = Value.ToString(Format, CultureInfo.CurrentCulture);

        private void OnKey(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (double.TryParse(_box.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double v)
                    && !double.IsNaN(v) && !double.IsInfinity(v))
                {
                    SetCurrentValue(ValueProperty, Math.Max(Minimum, Math.Min(Maximum, v)));
                    ValueCommitted?.Invoke(this, EventArgs.Empty);
                }
                ShowValue();
                _box.SelectAll();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape) { ShowValue(); e.Handled = true; }
        }

        // Leaving the field without pressing Enter discards the edit.
        private void OnLostFocus(object sender, KeyboardFocusChangedEventArgs e) => ShowValue();
    }

    public class TextDisplay : HmiControl
    {
        public static readonly DependencyProperty TextProperty = Dp.Reg<TextDisplay, string>(nameof(Text), "");
        public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    }

    public class TextInput : HmiControl
    {
        public static readonly DependencyProperty TextProperty = Dp.Reg<TextInput, string>(nameof(Text), "", null, true);
        public static readonly DependencyProperty MaxLengthProperty = Dp.Reg<TextInput, int>(nameof(MaxLength), 32);
        public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
        public int MaxLength { get => (int)GetValue(MaxLengthProperty); set => SetValue(MaxLengthProperty, value); }
    }

    /// <summary>Base for the live clock tools. The timer only runs while the control is on screen.</summary>
    public abstract class ClockControl : HmiControl
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };

        private static readonly DependencyPropertyKey TextKey = DependencyProperty.RegisterReadOnly(
            "Text", typeof(string), typeof(ClockControl), new PropertyMetadata(""));
        public static readonly DependencyProperty TextProperty = TextKey.DependencyProperty;
        public static readonly DependencyProperty FormatProperty = Dp.Reg<ClockControl, string>(nameof(Format), null,
            (d, e) => ((ClockControl)d).Tick());

        public string Text => (string)GetValue(TextProperty);
        public string Format { get => (string)GetValue(FormatProperty); set => SetValue(FormatProperty, value); }
        protected abstract string DefaultFormat { get; }

        protected ClockControl()
        {
            _timer.Tick += (s, e) => Tick();
            Loaded += (s, e) => { Tick(); _timer.Start(); };
            Unloaded += (s, e) => _timer.Stop();
        }

        private void Tick() => SetValue(TextKey, DateTime.Now.ToString(Format ?? DefaultFormat));
    }

    public class DateDisplay : ClockControl { protected override string DefaultFormat => "dd-MM-yyyy"; }
    public class TimeDisplay : ClockControl { protected override string DefaultFormat => "HH:mm:ss"; }
}
