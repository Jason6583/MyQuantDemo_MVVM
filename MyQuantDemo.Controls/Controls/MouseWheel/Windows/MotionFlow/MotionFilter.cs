using System;
namespace MyQuantDemo.Controls.MouseWheel.Windows.MotionFlow
{
    public interface IMotionFilter
    {
        void NewInputDelta(TimeSpan t, double delta, IMotionInfo info);
        double NextOutputDelta(TimeSpan t);
    }
}