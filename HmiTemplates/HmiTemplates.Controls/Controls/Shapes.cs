using System.Windows;
using System.Windows.Controls;

namespace HmiTemplates
{
    // Named with an "Hmi" prefix so they do not clash with System.Windows.Shapes.
    public class HmiRectangle : HmiControl { }
    public class HmiCircle : HmiControl { }

    public class HmiLine : HmiControl
    {
        public static readonly DependencyProperty OrientationProperty = Dp.Reg<HmiLine, Orientation>(nameof(Orientation), Orientation.Horizontal);
        public Orientation Orientation { get => (Orientation)GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    }

    /// <summary>Section divider with an optional caption.</summary>
    public class DividerLine : HmiControl { }
}
