using System.Windows;

namespace HmiTemplates
{
    public enum BitSwitchMode { Alternate, Momentary, Set, Reset }

    public class BitSwitch : HmiButton
    {
        public static readonly DependencyProperty ModeProperty = Dp.Reg<BitSwitch, BitSwitchMode>(nameof(Mode), BitSwitchMode.Alternate);
        public BitSwitchMode Mode { get => (BitSwitchMode)GetValue(ModeProperty); set => SetValue(ModeProperty, value); }
        protected override object ActionParameter => IsOn;
        // Momentary reports press and release from OnIsPressedChanged instead.
        protected override bool RaisesActionOnClick => Mode != BitSwitchMode.Momentary;

        protected override void OnClick()
        {
            // SetCurrentValue keeps any data binding on IsOn alive.
            if (Mode == BitSwitchMode.Alternate) SetCurrentValue(IsOnProperty, !IsOn);
            else if (Mode == BitSwitchMode.Set) SetCurrentValue(IsOnProperty, true);
            else if (Mode == BitSwitchMode.Reset) SetCurrentValue(IsOnProperty, false);
            base.OnClick();
        }

        // Momentary: ON while the button is held, OFF as soon as the press ends.
        protected override void OnIsPressedChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnIsPressedChanged(e);
            if (Mode != BitSwitchMode.Momentary) return;
            SetCurrentValue(IsOnProperty, IsPressed);
            RaiseAction(nameof(BitSwitch), IsPressed);
        }
    }

    public class WordSwitch : HmiButton
    {
        public static readonly DependencyProperty WriteValueProperty = Dp.Reg<WordSwitch, int>(nameof(WriteValue), 0);
        public int WriteValue { get => (int)GetValue(WriteValueProperty); set => SetValue(WriteValueProperty, value); }
        protected override object ActionParameter => WriteValue;
    }

    public class GoToScreenSwitch : HmiButton
    {
        public static readonly DependencyProperty TargetScreenProperty = Dp.Reg<GoToScreenSwitch, int>(nameof(TargetScreen), 1);
        public int TargetScreen { get => (int)GetValue(TargetScreenProperty); set => SetValue(TargetScreenProperty, value); }
        protected override object ActionParameter => TargetScreen;
    }

    public class ChangeStationSwitch : HmiButton
    {
        public static readonly DependencyProperty StationNumberProperty = Dp.Reg<ChangeStationSwitch, int>(nameof(StationNumber), 0);
        public int StationNumber { get => (int)GetValue(StationNumberProperty); set => SetValue(StationNumberProperty, value); }
        protected override object ActionParameter => StationNumber;
    }

    public class SpecialFunctionSwitch : HmiButton
    {
        public static readonly DependencyProperty FunctionNameProperty = Dp.Reg<SpecialFunctionSwitch, string>(nameof(FunctionName), "");
        public string FunctionName { get => (string)GetValue(FunctionNameProperty); set => SetValue(FunctionNameProperty, value); }
        protected override object ActionParameter => FunctionName;
    }

    public class KeyWindowDisplaySwitch : HmiButton
    {
        public static readonly DependencyProperty KeyWindowNumberProperty = Dp.Reg<KeyWindowDisplaySwitch, int>(nameof(KeyWindowNumber), 1);
        public int KeyWindowNumber { get => (int)GetValue(KeyWindowNumberProperty); set => SetValue(KeyWindowNumberProperty, value); }
        protected override object ActionParameter => KeyWindowNumber;
    }

    public class KeyCodeSwitch : HmiButton
    {
        public static readonly DependencyProperty KeyCodeProperty = Dp.Reg<KeyCodeSwitch, string>(nameof(KeyCode), "ENT");
        public string KeyCode { get => (string)GetValue(KeyCodeProperty); set => SetValue(KeyCodeProperty, value); }
        protected override object ActionParameter => KeyCode;

        public KeyCodeSwitch()
        {
            // A keypad key must not take focus away from the input field it types into.
            Focusable = false;
        }
    }
}
