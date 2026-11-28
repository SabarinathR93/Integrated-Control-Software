using System;
using System.Windows;
using System.Windows.Media;

namespace HmiTemplates
{
    /// <summary>A track filled to Ratio (0..1). Used by tanks and bar meters.</summary>
    public class FillBar : FrameworkElement
    {
        private static DependencyProperty Render<T>(string name, T def) => DependencyProperty.Register(
            name, typeof(T), typeof(FillBar), new FrameworkPropertyMetadata(def, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty RatioProperty = Render(nameof(Ratio), 0d);
        public static readonly DependencyProperty IsVerticalProperty = Render(nameof(IsVertical), true);
        public static readonly DependencyProperty RadiusProperty = Render(nameof(Radius), 0d);
        public static readonly DependencyProperty TrackBrushProperty = Render<Brush>(nameof(TrackBrush), Brushes.LightGray);
        public static readonly DependencyProperty FillBrushProperty = Render<Brush>(nameof(FillBrush), Brushes.SteelBlue);
        public static readonly DependencyProperty OutlineBrushProperty = Render<Brush>(nameof(OutlineBrush), Brushes.Gray);

        public double Ratio { get => (double)GetValue(RatioProperty); set => SetValue(RatioProperty, value); }
        public bool IsVertical { get => (bool)GetValue(IsVerticalProperty); set => SetValue(IsVerticalProperty, value); }
        public double Radius { get => (double)GetValue(RadiusProperty); set => SetValue(RadiusProperty, value); }
        public Brush TrackBrush { get => (Brush)GetValue(TrackBrushProperty); set => SetValue(TrackBrushProperty, value); }
        public Brush FillBrush { get => (Brush)GetValue(FillBrushProperty); set => SetValue(FillBrushProperty, value); }
        public Brush OutlineBrush { get => (Brush)GetValue(OutlineBrushProperty); set => SetValue(OutlineBrushProperty, value); }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;
            var all = new Rect(0, 0, w, h);
            double ratio = Math.Max(0, Math.Min(1, Ratio));

            dc.PushClip(new RectangleGeometry(all, Radius, Radius));
            dc.DrawRectangle(TrackBrush, null, all);
            var fill = IsVertical ? new Rect(0, h * (1 - ratio), w, h * ratio) : new Rect(0, 0, w * ratio, h);
            dc.DrawRectangle(FillBrush, null, fill);
            dc.Pop();
            dc.DrawRoundedRectangle(null, new Pen(OutlineBrush, 1.5), all, Radius, Radius);
        }
    }
}
