using System.Windows;

namespace HmiTemplates
{
    /// <summary>Tank level follows Value between Minimum and Maximum.</summary>
    public class ProcessTank : HmiRangeControl { }
    public class MotorDrive : HmiControl { }
    public class Pump : HmiControl { }
    /// <summary>IsOn = open.</summary>
    public class Valve : HmiControl { }
    /// <summary>IsOn = extended.</summary>
    public class Cylinder : HmiControl { }
    /// <summary>IsOn = flowing.</summary>
    public class PipeConduit : HmiControl { }
    /// <summary>IsOn = running.</summary>
    public class Conveyor : HmiControl { }
}
