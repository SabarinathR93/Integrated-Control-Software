using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HmiTemplates
{
    public abstract class NotifyBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void Set<T>(ref T field, T value, [CallerMemberName] string name = null)
        {
            if (Equals(field, value)) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class AlarmItem : NotifyBase
    {
        private string _status = "Active";
        public DateTime Time { get; set; } = DateTime.Now;
        public string Code { get; set; }
        public string Message { get; set; }
        public string Status { get => _status; set => Set(ref _status, value); }
    }

    public class RecipeItem : NotifyBase
    {
        private string _value;
        public string Name { get; set; }
        public string Value { get => _value; set => Set(ref _value, value); }
        public string Unit { get; set; }
    }

    /// <summary>Base for tools that list rows. Bind ItemsSource to an ObservableCollection.</summary>
    public class HmiListControl : HmiControl
    {
        public static readonly DependencyProperty ItemsSourceProperty = Dp.Reg<HmiListControl, IEnumerable>(nameof(ItemsSource));
        public static readonly DependencyProperty SelectedItemProperty = Dp.Reg<HmiListControl, object>(nameof(SelectedItem), null, null, true);
        public IEnumerable ItemsSource { get => (IEnumerable)GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
        public object SelectedItem { get => GetValue(SelectedItemProperty); set => SetValue(SelectedItemProperty, value); }
    }

    public class AlarmHistory : HmiListControl { }
    public class UserAlarmDisplay : HmiListControl { }
    public class RecipeDisplay : HmiListControl { }

    public class SimpleAlarmDisplay : HmiControl
    {
        public static readonly DependencyProperty MessageProperty = Dp.Reg<SimpleAlarmDisplay, string>(nameof(Message), "");
        public string Message { get => (string)GetValue(MessageProperty); set => SetValue(MessageProperty, value); }
    }

    /// <summary>Acknowledge button. Handle ActionRequested or bind Command.</summary>
    public class AlarmAcknowledge : HmiButton { }
    /// <summary>Reset button. Handle ActionRequested or bind Command.</summary>
    public class AlarmReset : HmiButton { }
}
