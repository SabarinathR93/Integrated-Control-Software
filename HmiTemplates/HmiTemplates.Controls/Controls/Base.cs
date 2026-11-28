using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace HmiTemplates
{
    /// <summary>Shorthand for registering dependency properties.</summary>
    internal static class Dp
    {
        public static DependencyProperty Reg<TOwner, T>(string name, T def = default,
            PropertyChangedCallback changed = null, bool twoWay = false)
        {
            var options = twoWay ? FrameworkPropertyMetadataOptions.BindsTwoWayByDefault
                                 : FrameworkPropertyMetadataOptions.None;
            return DependencyProperty.Register(name, typeof(T), typeof(TOwner),
                new FrameworkPropertyMetadata(def, options, changed));
        }
    }

    /// <summary>Base class of every non-button HMI tool.</summary>
    public class HmiControl : Control
    {
        public static readonly DependencyProperty LabelProperty = Dp.Reg<HmiControl, string>(nameof(Label), "");
        public static readonly DependencyProperty AddressProperty = Dp.Reg<HmiControl, string>(nameof(Address), "");
        public static readonly DependencyProperty IsOnProperty = Dp.Reg<HmiControl, bool>(nameof(IsOn), false, null, true);

        public string Label { get => (string)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
        /// <summary>PLC device address, for example M100 or D200. Your communication layer reads this.</summary>
        public string Address { get => (string)GetValue(AddressProperty); set => SetValue(AddressProperty, value); }
        public bool IsOn { get => (bool)GetValue(IsOnProperty); set => SetValue(IsOnProperty, value); }

        // Each tool picks up the default template written for its own type.
        public HmiControl() => DefaultStyleKey = GetType();
    }

    /// <summary>Base class for tools that show a number inside a range.</summary>
    public class HmiRangeControl : HmiControl
    {
        public static readonly DependencyProperty ValueProperty = Dp.Reg<HmiRangeControl, double>(nameof(Value), 0d, OnRangeChanged, true);
        public static readonly DependencyProperty MinimumProperty = Dp.Reg<HmiRangeControl, double>(nameof(Minimum), 0d, OnRangeChanged);
        public static readonly DependencyProperty MaximumProperty = Dp.Reg<HmiRangeControl, double>(nameof(Maximum), 100d, OnRangeChanged);
        public static readonly DependencyProperty UnitProperty = Dp.Reg<HmiRangeControl, string>(nameof(Unit), "", OnRangeChanged);
        public static readonly DependencyProperty FormatProperty = Dp.Reg<HmiRangeControl, string>(nameof(Format), "0.#", OnRangeChanged);

        private static readonly DependencyPropertyKey RatioKey = DependencyProperty.RegisterReadOnly(
            nameof(Ratio), typeof(double), typeof(HmiRangeControl), new PropertyMetadata(0d));
        public static readonly DependencyProperty RatioProperty = RatioKey.DependencyProperty;

        private static readonly DependencyPropertyKey DisplayTextKey = DependencyProperty.RegisterReadOnly(
            nameof(DisplayText), typeof(string), typeof(HmiRangeControl), new PropertyMetadata("0"));
        public static readonly DependencyProperty DisplayTextProperty = DisplayTextKey.DependencyProperty;

        public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
        public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
        public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
        public string Unit { get => (string)GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
        public string Format { get => (string)GetValue(FormatProperty); set => SetValue(FormatProperty, value); }
        /// <summary>Value scaled to 0..1.</summary>
        public double Ratio => (double)GetValue(RatioProperty);
        public string DisplayText => (string)GetValue(DisplayTextProperty);

        public HmiRangeControl() => Refresh();

        private static void OnRangeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((HmiRangeControl)d).Refresh();

        private void Refresh()
        {
            double span = Maximum - Minimum;
            double ratio = span > 0 ? (Value - Minimum) / span : 0;
            if (double.IsNaN(ratio)) ratio = 0;
            SetValue(RatioKey, Math.Max(0, Math.Min(1, ratio)));
            string number = Value.ToString(Format, CultureInfo.CurrentCulture);
            SetValue(DisplayTextKey, string.IsNullOrEmpty(Unit) ? number : number + " " + Unit);
        }
    }

    public class HmiActionEventArgs : RoutedEventArgs
    {
        public HmiActionEventArgs(RoutedEvent e, object source, string action, object parameter) : base(e, source)
        {
            Action = action;
            Parameter = parameter;
        }
        public string Action { get; }
        public object Parameter { get; }
    }

    /// <summary>
    /// Base class of every switch/button tool. A click raises ActionRequested (bubbling),
    /// so one handler on the window can serve every switch.
    /// </summary>
    public class HmiButton : ButtonBase
    {
        public static readonly DependencyProperty LabelProperty = Dp.Reg<HmiButton, string>(nameof(Label), "");
        public static readonly DependencyProperty AddressProperty = Dp.Reg<HmiButton, string>(nameof(Address), "");
        public static readonly DependencyProperty IsOnProperty = Dp.Reg<HmiButton, bool>(nameof(IsOn), false, null, true);

        public static readonly RoutedEvent ActionRequestedEvent = EventManager.RegisterRoutedEvent(
            "ActionRequested", RoutingStrategy.Bubble, typeof(EventHandler<HmiActionEventArgs>), typeof(HmiButton));

        public event EventHandler<HmiActionEventArgs> ActionRequested
        {
            add => AddHandler(ActionRequestedEvent, value);
            remove => RemoveHandler(ActionRequestedEvent, value);
        }

        public string Label { get => (string)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
        public string Address { get => (string)GetValue(AddressProperty); set => SetValue(AddressProperty, value); }
        public bool IsOn { get => (bool)GetValue(IsOnProperty); set => SetValue(IsOnProperty, value); }

        public HmiButton() => DefaultStyleKey = GetType();

        protected virtual bool RaisesActionOnClick => true;
        protected virtual string ActionName => GetType().Name;
        protected virtual object ActionParameter => Address;

        protected void RaiseAction(string action, object parameter) =>
            RaiseEvent(new HmiActionEventArgs(ActionRequestedEvent, this, action, parameter));

        protected override void OnClick()
        {
            base.OnClick();
            if (RaisesActionOnClick) RaiseAction(ActionName, ActionParameter);
        }
    }
}
