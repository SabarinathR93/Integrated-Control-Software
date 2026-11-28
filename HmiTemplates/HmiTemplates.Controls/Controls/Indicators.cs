using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace HmiTemplates
{
    public class BitLamp : HmiControl { }

    /// <summary>Multi-state lamp. State 0..3 selects off / on / warning / alarm.</summary>
    public class WordLamp : HmiControl
    {
        public static readonly DependencyProperty StateProperty = Dp.Reg<WordLamp, int>(nameof(State), 0);
        public int State { get => (int)GetValue(StateProperty); set => SetValue(StateProperty, value); }
    }

    public class TowerLight : HmiControl
    {
        public static readonly DependencyProperty RedOnProperty = Dp.Reg<TowerLight, bool>(nameof(RedOn));
        public static readonly DependencyProperty AmberOnProperty = Dp.Reg<TowerLight, bool>(nameof(AmberOn));
        public static readonly DependencyProperty GreenOnProperty = Dp.Reg<TowerLight, bool>(nameof(GreenOn));
        public bool RedOn { get => (bool)GetValue(RedOnProperty); set => SetValue(RedOnProperty, value); }
        public bool AmberOn { get => (bool)GetValue(AmberOnProperty); set => SetValue(AmberOnProperty, value); }
        public bool GreenOn { get => (bool)GetValue(GreenOnProperty); set => SetValue(GreenOnProperty, value); }
    }

    public class PilotLed : HmiControl { }

    /// <summary>Flashes while IsOn is true.</summary>
    public class AlarmBeacon : HmiControl { }

    public enum AlarmState { Normal, Active, Acknowledged }

    /// <summary>Flashes when Active, steady when Acknowledged.</summary>
    public class AlarmStatusLamp : HmiControl
    {
        public static readonly DependencyProperty StateProperty = Dp.Reg<AlarmStatusLamp, AlarmState>(nameof(State));
        public AlarmState State { get => (AlarmState)GetValue(StateProperty); set => SetValue(StateProperty, value); }
    }
}
