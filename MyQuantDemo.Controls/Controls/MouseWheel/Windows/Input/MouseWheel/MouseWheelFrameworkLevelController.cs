using System.Windows;

namespace MyQuantDemo.Controls.MouseWheel.Windows.Input
{
    public class MouseWheelFrameworkLevelController : MouseWheelController
    {
        public MouseWheelFrameworkLevelController(IFrameworkLevelElement frameworkLevelElement)
          : base(frameworkLevelElement)
        {
            frameworkLevelElement.Unloaded += OnElementUnloaded;
        }
        public IFrameworkLevelElement FrameworkLevelElement
        {
            get
            {
                return InputLevelElement as IFrameworkLevelElement;
            }
        }
        public override void Dispose()
        {
            FrameworkLevelElement.Unloaded -= OnElementUnloaded;
            base.Dispose();
        }
        private void OnElementUnloaded(object sender, RoutedEventArgs e)
        {
            Unload();
        }
    }
}
