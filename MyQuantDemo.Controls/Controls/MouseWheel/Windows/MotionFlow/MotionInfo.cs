using System;

namespace MyQuantDemo.Controls.MouseWheel.Windows.MotionFlow
{
    public interface IMotionInfo
    {
        IMotionInfo Source
        {
            get;
        }
        TimeSpan Time
        {
            get;
        }
        TimeSpan Delay
        {
            get;
        }
        double Velocity
        {
            get;
        }
        double Speed
        {
            get;
        }
        int NativeDirection
        {
            get;
        }
        int Direction
        {
            get;
        }
        bool DirectionChanged
        {
            get;
        }
    }
}
