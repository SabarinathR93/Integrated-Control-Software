using System;
using System.Windows;
using System.Windows.Media;

namespace HmiTemplates
{
    /// <summary>Draws the arc, ticks and needle used by Gauge, SectorMeter and SemicircleMeter.</summary>
    public class ArcScale : FrameworkElement
    {
        private static DependencyProperty Render<T>(string name, T def) => DependencyProperty.Register(
            name, typeof(T), typeof(ArcScale), new FrameworkPropertyMetadata(def, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty RatioProperty = Render(nameof(Ratio), 0d);
        public static readonly DependencyProperty StartAngleProperty = Render(nameof(StartAngle), 135d);
        public static readonly DependencyProperty SweepAngleProperty = Render(nameof(SweepAngle), 270d);
        public static readonly DependencyProperty ThicknessProperty = Render(nameof(Thickness), 10d);
        public static readonly DependencyProperty ShowNeedleProperty = Render(nameof(ShowNeedle), true);
        public static readonly DependencyProperty FillSectorProperty = Render(nameof(FillSector), false);
        public static readonly DependencyProperty TrackBrushProperty = Render<Brush>(nameof(TrackBrush), Brushes.LightGray);
        public static readonly DependencyProperty ValueBrushProperty = Render<Brush>(nameof(ValueBrush), Brushes.SteelBlue);
        public static readonly DependencyProperty NeedleBrushProperty = Render<Brush>(nameof(NeedleBrush), Brushes.Black);

        public double Ratio { get => (double)GetValue(RatioProperty); set => SetValue(RatioProperty, value); }
        /// <summary>Degrees, clockwise from the 3 o'clock position.</summary>
        public double StartAngle { get => (double)GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
        public double SweepAngle { get => (double)GetValue(SweepAngleProperty); set => SetValue(SweepAngleProperty, value); }
        public double Thickness { get => (double)GetValue(ThicknessProperty); set => SetValue(ThicknessProperty, value); }
        public bool ShowNeedle { get => (bool)GetValue(ShowNeedleProperty); set => SetValue(ShowNeedleProperty, value); }
        public bool FillSector { get => (bool)GetValue(FillSectorProperty); set => SetValue(FillSectorProperty, value); }
        public Brush TrackBrush { get => (Brush)GetValue(TrackBrushProperty); set => SetValue(TrackBrushProperty, value); }
        public Brush ValueBrush { get => (Brush)GetValue(ValueBrushProperty); set => SetValue(ValueBrushProperty, value); }
        public Brush NeedleBrush { get => (Brush)GetValue(NeedleBrushProperty); set => SetValue(NeedleBrushProperty, value); }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w <= 0 || h <= 0) return;

            // Fit the part of the circle actually used into the available space.
            double minX = 0, maxX = 0, minY = 0, maxY = 0;
            for (int i = 0; i <= 72; i++)
            {
                Point u = At(new Point(0, 0), 1, StartAngle + SweepAngle * i / 72);
                minX = Math.Min(minX, u.X); maxX = Math.Max(maxX, u.X);
                minY = Math.Min(minY, u.Y); maxY = Math.Max(maxY, u.Y);
            }
            double pad = Thickness / 2 + 3;
            double r = Math.Min((w - 2 * pad) / (maxX - minX), (h - 2 * pad) / (maxY - minY));
            if (r <= 4) return;
            var c = new Point(w / 2 - r * (minX + maxX) / 2, h / 2 - r * (minY + maxY) / 2);
            double ratio = Math.Max(0, Math.Min(1, Ratio));

            if (FillSector)
            {
                dc.DrawGeometry(TrackBrush, null, Arc(c, r, StartAngle, SweepAngle, true));
                if (ratio > 0) dc.DrawGeometry(ValueBrush, null, Arc(c, r, StartAngle, SweepAngle * ratio, true));
            }
            else
            {
                dc.DrawGeometry(null, new Pen(TrackBrush, Thickness), Arc(c, r, StartAngle, SweepAngle, false));
                if (ratio > 0) dc.DrawGeometry(null, new Pen(ValueBrush, Thickness), Arc(c, r, StartAngle, SweepAngle * ratio, false));
            }

            var tick = new Pen(NeedleBrush, 1);
            for (int i = 0; i <= 10; i++)
            {
                double a = StartAngle + SweepAngle * i / 10;
                dc.DrawLine(tick, At(c, r - Thickness / 2 - 2, a), At(c, r - Thickness / 2 - (i % 5 == 0 ? 10 : 6), a));
            }

            if (!ShowNeedle) return;
            dc.DrawLine(new Pen(NeedleBrush, 3) { EndLineCap = PenLineCap.Triangle },
                c, At(c, r - Thickness, StartAngle + SweepAngle * ratio));
            dc.DrawEllipse(NeedleBrush, null, c, 5, 5);
        }

        private static Point At(Point c, double r, double degrees)
        {
            double a = degrees * Math.PI / 180;
            return new Point(c.X + r * Math.Cos(a), c.Y + r * Math.Sin(a));
        }

        private static Geometry Arc(Point c, double r, double start, double sweep, bool pie)
        {
            sweep = Math.Min(sweep, 359.9);
            var g = new StreamGeometry();
            using (var ctx = g.Open())
            {
                ctx.BeginFigure(pie ? c : At(c, r, start), pie, pie);
                if (pie) ctx.LineTo(At(c, r, start), true, false);
                ctx.ArcTo(At(c, r, start + sweep), new Size(r, r), 0, sweep > 180, SweepDirection.Clockwise, true, false);
            }
            g.Freeze();
            return g;
        }
    }

    /// <summary>Draws grid, axis labels and either a line or bars.</summary>
    public class PlotArea : FrameworkElement
    {
        private static DependencyProperty Render<T>(string name, T def) => DependencyProperty.Register(
            name, typeof(T), typeof(PlotArea), new FrameworkPropertyMetadata(def, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ValuesProperty = Render<DoubleCollection>(nameof(Values), null);
        public static readonly DependencyProperty MinimumProperty = Render(nameof(Minimum), 0d);
        public static readonly DependencyProperty MaximumProperty = Render(nameof(Maximum), 100d);
        public static readonly DependencyProperty IsBarsProperty = Render(nameof(IsBars), false);
        public static readonly DependencyProperty StartLabelProperty = Render(nameof(StartLabel), "");
        public static readonly DependencyProperty EndLabelProperty = Render(nameof(EndLabel), "");
        public static readonly DependencyProperty SeriesBrushProperty = Render<Brush>(nameof(SeriesBrush), Brushes.SteelBlue);
        public static readonly DependencyProperty GridBrushProperty = Render<Brush>(nameof(GridBrush), Brushes.LightGray);
        public static readonly DependencyProperty LabelBrushProperty = Render<Brush>(nameof(LabelBrush), Brushes.Gray);

        public DoubleCollection Values { get => (DoubleCollection)GetValue(ValuesProperty); set => SetValue(ValuesProperty, value); }
        public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
        public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
        public bool IsBars { get => (bool)GetValue(IsBarsProperty); set => SetValue(IsBarsProperty, value); }
        public string StartLabel { get => (string)GetValue(StartLabelProperty); set => SetValue(StartLabelProperty, value); }
        public string EndLabel { get => (string)GetValue(EndLabelProperty); set => SetValue(EndLabelProperty, value); }
        public Brush SeriesBrush { get => (Brush)GetValue(SeriesBrushProperty); set => SetValue(SeriesBrushProperty, value); }
        public Brush GridBrush { get => (Brush)GetValue(GridBrushProperty); set => SetValue(GridBrushProperty, value); }
        public Brush LabelBrush { get => (Brush)GetValue(LabelBrushProperty); set => SetValue(LabelBrushProperty, value); }

        protected override void OnRender(DrawingContext dc)
        {
            const double left = 34, bottom = 16, top = 6;
            double w = ActualWidth - left - 4, h = ActualHeight - bottom - top;
            double span = Maximum - Minimum;
            if (w <= 0 || h <= 0 || span <= 0) return;

            var grid = new Pen(GridBrush, 1);
            for (int i = 0; i <= 4; i++)
            {
                double y = top + h * i / 4;
                dc.DrawLine(grid, new Point(left, y), new Point(left + w, y));
                Text(dc, (Maximum - span * i / 4).ToString("0.#"), 0, y - 7);
            }
            Text(dc, StartLabel, left, top + h + 1);
            if (!string.IsNullOrEmpty(EndLabel)) Text(dc, EndLabel, left + w - Make(EndLabel).Width, top + h + 1);

            var v = Values;
            if (v == null || v.Count == 0) return;
            Func<double, double> toY = x => top + h * (1 - Math.Max(0, Math.Min(1, (x - Minimum) / span)));

            if (IsBars)
            {
                double slot = w / v.Count;
                for (int i = 0; i < v.Count; i++)
                {
                    double y = toY(v[i]);
                    dc.DrawRectangle(SeriesBrush, null, new Rect(left + slot * i + slot * 0.2, y, slot * 0.6, top + h - y));
                }
                return;
            }
            var pen = new Pen(SeriesBrush, 2) { LineJoin = PenLineJoin.Round };
            if (v.Count == 1) { dc.DrawEllipse(SeriesBrush, null, new Point(left, toY(v[0])), 2, 2); return; }
            for (int i = 1; i < v.Count; i++)
                dc.DrawLine(pen, new Point(left + w * (i - 1) / (v.Count - 1), toY(v[i - 1])),
                                 new Point(left + w * i / (v.Count - 1), toY(v[i])));
        }

        private FormattedText Make(string s) => new FormattedText(s ?? "", System.Globalization.CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight, new Typeface("Segoe UI"), 10, LabelBrush, VisualTreeHelper.GetDpi(this).PixelsPerDip);

        private void Text(DrawingContext dc, string s, double x, double y) => dc.DrawText(Make(s), new Point(x, y));
    }
}
