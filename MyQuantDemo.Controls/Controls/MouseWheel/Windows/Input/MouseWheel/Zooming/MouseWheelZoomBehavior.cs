using System;
using System.Windows;
using MyQuantDemo.Controls.MouseWheel.Windows.MotionFlow;
namespace MyQuantDemo.Controls.MouseWheel.Windows.Input
{
    public class MouseWheelZoomBehavior : MouseWheelBehavior
    {
        private MouseWheelDebouncing _debouncing;
        public MouseWheelZoomBehavior(IMouseWheelClient client)
          : base(client)
        {
            var element = Client.Controller.Element;
            NestedMotionEnabled = MouseWheel.GetNestedZoom(element);
            Debouncing = MouseWheel.GetZoomDebouncing(element);
            MouseWheel.NestedZoomProperty.AddValueChanged(element, OnNestedZoomChanged);
            MouseWheel.ZoomDebouncingProperty.AddValueChanged(element, OnDebouncingChanged);
        }
        public override void Dispose()
        {
            var element = Client.Controller.Element;
            MouseWheel.NestedZoomProperty.RemoveValueChanged(element, OnNestedZoomChanged);
            MouseWheel.ZoomDebouncingProperty.RemoveValueChanged(element, OnDebouncingChanged);
            base.Dispose();
        }
        public override bool NestedMotionEnabled { get; protected set; }
        public override MouseWheelDebouncing Debouncing
        {
            get { return _debouncing; }
            protected set
            {
                if (_debouncing == value) return;
                _debouncing = value;
                InvalidateShaft();
            }
        }
        private void OnNestedZoomChanged(object sender, EventArgs e)
        {
            NestedMotionEnabled = MouseWheel.GetNestedZoom(sender as DependencyObject);
        }
        private void OnDebouncingChanged(object sender, EventArgs e)
        {
            Debouncing = MouseWheel.GetZoomDebouncing(sender as DependencyObject);
        }
    }
    public class MouseWheelSmoothZoomBehavior : MouseWheelZoomBehavior
    {
        private readonly MotionSmoothingTarget _motionSmoothing;
        public MouseWheelSmoothZoomBehavior(IMouseWheelClient client, IMotionFilter motionFilter)
          : base(client)
        {
            _motionSmoothing = new MotionSmoothingTarget(motionFilter) { Next = this };
        }
        public override void Dispose()
        {
            _motionSmoothing.Dispose();
            base.Dispose();
        }
        protected override IMotionTarget MotionInput
        {
            get { return _motionSmoothing; }
        }
    }
}
