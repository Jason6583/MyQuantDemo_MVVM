using System;
using System.Windows;
using MyQuantDemo.Controls.MouseWheel.Windows.MotionFlow;
namespace MyQuantDemo.Controls.MouseWheel.Windows.Input
{
    public class MouseWheeQuantiacsptationBehavior : MouseWheelBehavior
    {
        private MouseWheelDebouncing _debouncing;
        public MouseWheeQuantiacsptationBehavior(IMouseWheelClient client)
          : base(client)
        {
            var element = Client.Controller.Element;
            NestedMotionEnabled = MouseWheel.GetNestedMotion(element);
            Debouncing = MouseWheel.GetDebouncing(element);
            MouseWheel.NestedMotionProperty.AddValueChanged(element, OnNestedMotionChanged);
            MouseWheel.DebouncingProperty.AddValueChanged(element, OnDebouncingChanged);
        }
        public override void Dispose()
        {
            var element = Client.Controller.Element;
            MouseWheel.NestedMotionProperty.RemoveValueChanged(element, OnNestedMotionChanged);
            MouseWheel.DebouncingProperty.RemoveValueChanged(element, OnDebouncingChanged);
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
        private void OnNestedMotionChanged(object sender, EventArgs e)
        {
            NestedMotionEnabled = MouseWheel.GetNestedMotion(sender as DependencyObject);
        }
        private void OnDebouncingChanged(object sender, EventArgs e)
        {
            Debouncing = MouseWheel.GetDebouncing(sender as DependencyObject);
        }
    }
    public class MouseWheelSmoothAdaptationBehavior : MouseWheeQuantiacsptationBehavior
    {
        private readonly MotionSmoothingTarget _motionSmoothing;
        public MouseWheelSmoothAdaptationBehavior(IMouseWheelClient client, IMotionFilter motionFilter)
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
