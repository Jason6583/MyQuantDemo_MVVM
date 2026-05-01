using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using MyQuantDemo.Controls.MouseWheel.Windows.MotionFlow;
namespace MyQuantDemo.Controls.MouseWheel.Windows.Input
{
    public abstract class MouseWheelScrollBehavior : MouseWheelBehavior
    {
        private MouseWheelScrollIncrement _scrollIncrement;
        private MouseWheelDebouncing _debouncing;
        public MouseWheelScrollBehavior(MouseWheelScrollClient scrollClient, IDisposable manipulator)
          : base(scrollClient, manipulator)
        {
            var element = Client.Controller.Element;
            if (scrollClient.Orientation == Orientation.Vertical)
            {
                NestedMotionEnabled = MouseWheel.GetNestedVScroll(element);
                MouseWheel.NestedVScrollProperty.AddValueChanged(element, OnNestedVScrollChanged);
            }
            else
            {
                NestedMotionEnabled = MouseWheel.GetNestedHScroll(element);
                MouseWheel.NestedHScrollProperty.AddValueChanged(element, OnNestedHScrollChanged);
            }
        }
        public override void Dispose()
        {
            var element = Client.Controller.Element;
            if (ScrollClient.Orientation == Orientation.Vertical)
                MouseWheel.NestedVScrollProperty.RemoveValueChanged(element, OnNestedVScrollChanged);
            else
                MouseWheel.NestedHScrollProperty.RemoveValueChanged(element, OnNestedHScrollChanged);
            if (_scrollIncrement != null)
                _scrollIncrement.PropertyChanged -= OnScrollIncrementPropertyChanged;
            base.Dispose();
        }
        protected override double MotionIncrement { get { return ScrollIncrement; } }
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
        public MouseWheelScrollClient ScrollClient { get { return Client as MouseWheelScrollClient; } }
        protected MouseWheelScrollIncrement ScrollIncrement
        {
            get { return _scrollIncrement; }
            set
            {
                if (_scrollIncrement == value) return;
                if (_scrollIncrement != null)
                    _scrollIncrement.PropertyChanged -= OnScrollIncrementPropertyChanged;
                _scrollIncrement = value;
                _scrollIncrement.PropertyChanged += OnScrollIncrementPropertyChanged;
                InvalidateShaft();
            }
        }
        private void OnNestedVScrollChanged(object sender, EventArgs e) { NestedMotionEnabled = MouseWheel.GetNestedVScroll(sender as DependencyObject); }
        private void OnNestedHScrollChanged(object sender, EventArgs e) { NestedMotionEnabled = MouseWheel.GetNestedHScroll(sender as DependencyObject); }
        private void OnScrollIncrementPropertyChanged(object sender, PropertyChangedEventArgs e) { InvalidateShaft(); }
    }
    public class MouseWheelLogicalScrollBehavior : MouseWheelScrollBehavior
    {
        public MouseWheelLogicalScrollBehavior(MouseWheelScrollClient scrollClient, IDisposable manipulator)
          : base(scrollClient, manipulator)
        {
            var element = Client.Controller.Element;
            if (scrollClient.Orientation == Orientation.Vertical)
            {
                Debouncing = MouseWheel.GetLogicalVScrollDebouncing(element);
                ScrollIncrement = MouseWheel.GetLogicalVScrollIncrement(element);
                MouseWheel.LogicalVScrollDebouncingProperty.AddValueChanged(element, OnDebouncingYChanged);
                MouseWheel.LogicalVScrollIncrementProperty.AddValueChanged(element, OnVScrollIncrementChanged);
            }
            else
            {
                Debouncing = MouseWheel.GetLogicalHScrollDebouncing(element);
                ScrollIncrement = MouseWheel.GetLogicalHScrollIncrement(element);
                MouseWheel.LogicalHScrollDebouncingProperty.AddValueChanged(element, OnDebouncingXChanged);
                MouseWheel.LogicalHScrollIncrementProperty.AddValueChanged(element, OnHScrollIncrementChanged);
            }
        }
        public override void Dispose()
        {
            var element = Client.Controller.Element;
            if (ScrollClient.Orientation == Orientation.Vertical)
            {
                MouseWheel.LogicalVScrollDebouncingProperty.RemoveValueChanged(element, OnDebouncingYChanged);
                MouseWheel.LogicalVScrollIncrementProperty.RemoveValueChanged(element, OnVScrollIncrementChanged);
            }
            else
            {
                MouseWheel.LogicalHScrollDebouncingProperty.RemoveValueChanged(element, OnDebouncingXChanged);
                MouseWheel.LogicalHScrollIncrementProperty.RemoveValueChanged(element, OnHScrollIncrementChanged);
            }
            base.Dispose();
        }
        protected override IMouseWheelShaft GetMotionShaft(MouseWheel wheel, IMouseWheelTransferCase transferCase)
        {
            switch (Debouncing)
            {
                case MouseWheelDebouncing.Auto: return GetMotionShaftAuto(wheel, transferCase, ScrollIncrement);
                case MouseWheelDebouncing.None: return transferCase[0];
                case MouseWheelDebouncing.Single: return transferCase[1];
                default: throw new NotImplementedException();
            }
        }
        protected override double CoerceSinkDelta(double sinkDelta) { return Math.Round(sinkDelta); }
        private void OnDebouncingYChanged(object sender, EventArgs e) { Debouncing = MouseWheel.GetLogicalVScrollDebouncing(sender as DependencyObject); }
        private void OnDebouncingXChanged(object sender, EventArgs e) { Debouncing = MouseWheel.GetLogicalHScrollDebouncing(sender as DependencyObject); }
        private void OnVScrollIncrementChanged(object sender, EventArgs e) { ScrollIncrement = MouseWheel.GetLogicalVScrollIncrement(sender as DependencyObject); }
        private void OnHScrollIncrementChanged(object sender, EventArgs e) { ScrollIncrement = MouseWheel.GetLogicalHScrollIncrement(sender as DependencyObject); }
    }
    public class MouseWheelFlowDocumentPageViewerScrollBehavior : MouseWheelBehavior
    {
        private MouseWheelDebouncing _debouncing;
        public MouseWheelFlowDocumentPageViewerScrollBehavior(IMouseWheelClient client)
          : base(client, null)
        {
            var element = Client.Controller.Element;
            NestedMotionEnabled = MouseWheel.GetNestedVScroll(element);
            Debouncing = MouseWheel.GetLogicalVScrollDebouncing(element);
            MouseWheel.NestedVScrollProperty.AddValueChanged(element, OnNestedVScrollChanged);
            MouseWheel.LogicalVScrollDebouncingProperty.AddValueChanged(element, OnDebouncingYChanged);
        }
        public override void Dispose()
        {
            var element = Client.Controller.Element;
            MouseWheel.NestedVScrollProperty.RemoveValueChanged(element, OnNestedVScrollChanged);
            MouseWheel.LogicalVScrollDebouncingProperty.RemoveValueChanged(element, OnDebouncingYChanged);
            base.Dispose();
        }
        protected override double CoerceSinkDelta(double sinkDelta) { return Math.Round(sinkDelta); }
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
        private void OnNestedVScrollChanged(object sender, EventArgs e)
        {
            NestedMotionEnabled = MouseWheel.GetNestedVScroll(sender as DependencyObject);
        }
        private void OnDebouncingYChanged(object sender, EventArgs e)
        {
            Debouncing = MouseWheel.GetLogicalVScrollDebouncing(sender as DependencyObject);
        }
    }
    public class MouseWheelPhysicalScrollBehavior : MouseWheelScrollBehavior
    {
        public MouseWheelPhysicalScrollBehavior(MouseWheelScrollClient scrollClient, IDisposable manipulator)
          : base(scrollClient, manipulator)
        {
            var element = Client.Controller.Element;
            if (scrollClient.Orientation == Orientation.Vertical)
            {
                Debouncing = MouseWheel.GetPhysicalVScrollDebouncing(element);
                ScrollIncrement = MouseWheel.GetPhysicalVScrollIncrement(element);
                MouseWheel.PhysicalVScrollDebouncingProperty.AddValueChanged(element, OnDebouncingYChanged);
                MouseWheel.PhysicalVScrollIncrementProperty.AddValueChanged(element, OnVScrollIncrementChanged);
            }
            else
            {
                Debouncing = MouseWheel.GetPhysicalHScrollDebouncing(element);
                ScrollIncrement = MouseWheel.GetPhysicalHScrollIncrement(element);
                MouseWheel.PhysicalHScrollDebouncingProperty.AddValueChanged(element, OnDebouncingXChanged);
                MouseWheel.PhysicalHScrollIncrementProperty.AddValueChanged(element, OnHScrollIncrementChanged);
            }
        }
        public override void Dispose()
        {
            var element = Client.Controller.Element;
            if (ScrollClient.Orientation == Orientation.Vertical)
            {
                MouseWheel.PhysicalVScrollDebouncingProperty.RemoveValueChanged(element, OnDebouncingYChanged);
                MouseWheel.PhysicalVScrollIncrementProperty.RemoveValueChanged(element, OnVScrollIncrementChanged);
            }
            else
            {
                MouseWheel.PhysicalHScrollDebouncingProperty.RemoveValueChanged(element, OnDebouncingXChanged);
                MouseWheel.PhysicalHScrollIncrementProperty.RemoveValueChanged(element, OnHScrollIncrementChanged);
            }
            base.Dispose();
        }
        private void OnDebouncingYChanged(object sender, EventArgs e)
        {
            Debouncing = MouseWheel.GetPhysicalVScrollDebouncing(sender as DependencyObject);
        }
        private void OnDebouncingXChanged(object sender, EventArgs e)
        {
            Debouncing = MouseWheel.GetPhysicalHScrollDebouncing(sender as DependencyObject);
        }
        private void OnVScrollIncrementChanged(object sender, EventArgs e)
        {
            ScrollIncrement = MouseWheel.GetPhysicalVScrollIncrement(sender as DependencyObject);
        }
        private void OnHScrollIncrementChanged(object sender, EventArgs e)
        {
            ScrollIncrement = MouseWheel.GetPhysicalHScrollIncrement(sender as DependencyObject);
        }
    }
    public class MouseWheelSmoothScrollBehavior : MouseWheelPhysicalScrollBehavior
    {
        private readonly MotionSmoothingTarget _motionSmoothing;
        public MouseWheelSmoothScrollBehavior(MouseWheelScrollClient scrollClient, IDisposable manipulator, IMotionFilter motionFilter)
          : base(scrollClient, manipulator)
        {
            _motionSmoothing = new MotionSmoothingTarget(motionFilter) { Next = this, Precision = SinkToNormalized(0.1) };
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