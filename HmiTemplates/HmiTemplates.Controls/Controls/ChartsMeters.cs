using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HmiTemplates
{
    /// <summary>Base for charts. Assign a new DoubleCollection to Values, or call AddPoint.</summary>
    public class HmiChartControl : HmiControl
    {
        public static readonly DependencyProperty ValuesProperty = Dp.Reg<HmiChartControl, DoubleCollection>(nameof(Values));
        public static readonly DependencyProperty MinimumProperty = Dp.Reg<HmiChartControl, double>(nameof(Minimum), 0d);
        public static readonly DependencyProperty MaximumProperty = Dp.Reg<HmiChartControl, double>(nameof(Maximum), 100d);
        public DoubleCollection Values { get => (DoubleCollection)GetValue(ValuesProperty); set => SetValue(ValuesProperty, value); }
        public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
        public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    }

    /// <summary>Live trend that keeps the newest Capacity samples.</summary>
    public class TrendGraph : HmiChartControl
    {
        public static readonly DependencyProperty CapacityProperty = Dp.Reg<TrendGraph, int>(nameof(Capacity), 60);
        public int Capacity { get => (int)GetValue(CapacityProperty); set => SetValue(CapacityProperty, value); }

        /// <summary>Call on the UI thread.</summary>
        public void AddPoint(double value)
        {
            var next = Values == null ? new DoubleCollection() : new DoubleCollection(Values);
            next.Add(value);
            while (next.Count > 0 && next.Count > Capacity) next.RemoveAt(0);
            SetCurrentValue(ValuesProperty, next);
        }
    }

    /// <summary>Stored data for a time period. Load Values from your database and set the two time labels.</summary>
    public class HistoryTrend : HmiChartControl
    {
        public static readonly DependencyProperty FromTextProperty = Dp.Reg<HistoryTrend, string>(nameof(FromText), "");
        public static readonly DependencyProperty ToTextProperty = Dp.Reg<HistoryTrend, string>(nameof(ToText), "");
        public string FromText { get => (string)GetValue(FromTextProperty); set => SetValue(FromTextProperty, value); }
        public string ToText { get => (string)GetValue(ToTextProperty); set => SetValue(ToTextProperty, value); }
    }

    public class BarGraph : HmiChartControl { }

    public class Gauge : HmiRangeControl { }
    public class SectorMeter : HmiRangeControl { }
    public class SemicircleMeter : HmiRangeControl { }
    public class VerticalBarMeter : HmiRangeControl { }
    public class HorizontalBarMeter : HmiRangeControl { }

    /// <summary>A normal WPF Slider with a label, unit and PLC address.</summary>
    public class AnalogSlider : Slider
    {
        public static readonly DependencyProperty LabelProperty = Dp.Reg<AnalogSlider, string>(nameof(Label), "");
        public static readonly DependencyProperty AddressProperty = Dp.Reg<AnalogSlider, string>(nameof(Address), "");
        public static readonly DependencyProperty UnitProperty = Dp.Reg<AnalogSlider, string>(nameof(Unit), "");
        public string Label { get => (string)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
        public string Address { get => (string)GetValue(AddressProperty); set => SetValue(AddressProperty, value); }
        public string Unit { get => (string)GetValue(UnitProperty); set => SetValue(UnitProperty, value); }

        public AnalogSlider() => DefaultStyleKey = typeof(AnalogSlider);
    }
}
