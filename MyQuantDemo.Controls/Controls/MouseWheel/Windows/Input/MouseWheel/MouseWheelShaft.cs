using MyQuantDemo.Controls.MouseWheel.Windows.MotionFlow;

namespace MyQuantDemo.Controls.MouseWheel.Windows.Input
{
    public interface IMouseWheelShaft : INativeMotionTransfer
    {
        int Resolution
        {
            get;
        }
    }
    public class MouseWheelShaft : NativeMotionTransfer, IMouseWheelShaft
    {
        // TODO: still to implement some resource management with parent transfer case.
        public MouseWheelShaft(int resolution)
        {
            Resolution = resolution;
        }
        public int Resolution
        {
            get; private set;
        }
    }
}
