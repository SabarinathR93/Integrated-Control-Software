# HMI Templates for Visual Studio (WPF, C#, .NET 8)

51 HMI tools, each usable in 4 styles: Classic3D, ModernFlat, Dark, HighPerformance.

**Status:** these files have not been built or run on Windows. Only file-level checks were done.
If Visual Studio reports errors on the first build, copy the Error List text and send it for fixing.

## Open it
1. Use Windows with Visual Studio 2022 (17.8 or later) and the **.NET desktop development** workload.
2. Unzip, then open `HmiTemplates.sln`.
3. Right-click **HmiTemplates.Gallery** > **Set as Startup Project**.
4. Press **F5**. Use the Style box to switch between the four styles.

## Use it in your own WPF project
1. Add `HmiTemplates.Controls` to your solution and add a project reference to it.
2. In `App.xaml`, merge ONE style:

```xml
<Application.Resources>
  <ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
      <ResourceDictionary Source="/HmiTemplates.Controls;component/Themes/Theme.Dark.xaml"/>
    </ResourceDictionary.MergedDictionaries>
  </ResourceDictionary>
</Application.Resources>
```

3. In a window, add `xmlns:h="clr-namespace:HmiTemplates;assembly=HmiTemplates.Controls"` and place tools:

```xml
<h:BitSwitch Label="Start" Address="M100" Mode="Momentary"/>
<h:NumericDisplay Label="Temperature" Address="D200" Unit="°C" Value="{Binding Temperature}"/>
```

## Connect to your PLC
The templates do **not** talk to a PLC. `Address` is only a stored text label.
Your communication code must:
- read the PLC and set `IsOn`, `Value`, `State`, `Index`, `Text` (use data binding; update on the UI thread);
- write operator changes back to the PLC;
- act on switches: handle `HmiButton.ActionRequested`, or bind `Command`.

```csharp
AddHandler(HmiButton.ActionRequestedEvent, new EventHandler<HmiActionEventArgs>((s, e) =>
{
    // e.Action is the switch type, e.g. "GoToScreenSwitch"
    // e.Parameter is its setting (screen number, key code, ON/OFF ...)
    var button = (HmiButton)e.OriginalSource;   // button.Address
}));
```

Screen changing, station changing, key windows, key codes, special functions, alarm logic,
recipe transfer and history storage are for your application to implement.

**Safety:** use hard-wired circuits for emergency stop and other safety functions, never these on-screen controls.
Take care with Momentary switches: your PLC logic should also clear the bit if communication is lost.

## All tools
| Group | Class names |
|---|---|
| Switches | BitSwitch, WordSwitch, GoToScreenSwitch, ChangeStationSwitch, SpecialFunctionSwitch, KeyWindowDisplaySwitch, KeyCodeSwitch |
| Lamps | BitLamp, WordLamp |
| Signal indicators | TowerLight, PilotLed, AlarmBeacon |
| Numeric | NumericDisplay, NumericInput |
| Alarms and events | AlarmHistory, AlarmAcknowledge, AlarmReset, AlarmStatusLamp |
| Text | TextDisplay, TextInput |
| Date / time | DateDisplay, TimeDisplay (use the PC clock) |
| Comments | BitComment, WordComment, SimpleComment |
| Parts | BitPart, WordPart, DisplayPart (you supply the images) |
| Alarm display | UserAlarmDisplay, SimpleAlarmDisplay |
| Recipes | RecipeDisplay (read-only list) |
| Process | ProcessTank, MotorDrive, Pump, Valve, Cylinder, PipeConduit, Conveyor |
| Charts and gauges | TrendGraph, HistoryTrend, Gauge, BarGraph |
| Meters | SectorMeter, SemicircleMeter, VerticalBarMeter, HorizontalBarMeter |
| Analog | AnalogSlider (horizontal only) |
| Shapes | HmiRectangle, HmiCircle, HmiLine, DividerLine |

## Change the look
- Colours and corners: `Themes/Theme.<Style>.xaml`
- Layout and drawing of a tool: the matching file in `Themes/` (Switches, Indicators, DataEntry, Alarms, CommentsParts, Process, ChartsMeters, Shapes)
- Size: set `Width` and `Height` on the tool.
