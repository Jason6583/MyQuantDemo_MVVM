using System;
using System.Windows;
using System.Windows.Controls;
using MyQuantDemo.Controls.Transitions;
namespace MyQuantDemo.Controls
{
    /// <summary>
    /// 
    /// </summary>
    [TemplateVisualState(GroupName="ActivationStates", Name = ActiveStateName)]
    [TemplateVisualState(GroupName = "ActivationStates", Name = InactiveStateName)]
    public class Underline : Control
    {
        public const string ActiveStateName = "Active";
        public const string InactiveStateName = "Inactive";
        static Underline()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(Underline), new FrameworkPropertyMetadata(typeof(Underline)));
        }
        public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
            nameof(IsActive), typeof(bool), typeof(Underline),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, IsActivePropertyChangedCallback));
        private static void IsActivePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
        {
            ((Underline)dependencyObject).GotoVisualState(!TransitionAssist.GetDisableTransitions(dependencyObject));
        }
        public bool IsActive
        {
            get { return (bool)GetValue(IsActiveProperty); }
            set { SetValue(IsActiveProperty, value); }
        }
        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
            nameof(CornerRadius), typeof(CornerRadius), typeof(Underline),
            new FrameworkPropertyMetadata(new CornerRadius(0), FrameworkPropertyMetadataOptions.AffectsRender, null));
        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            GotoVisualState(false);
        }
        private void GotoVisualState(bool useTransitions)
        {
            VisualStateManager.GoToState(this, SelectStateName(), useTransitions);
        }
        private string SelectStateName()
        {
            return IsActive ? ActiveStateName : InactiveStateName;
        }
    }
    [TemplatePart(Name = UnderlineBorderPartName, Type = typeof(Border))]
    public class UnderLine : ContentControl
    {
        public const string UnderlineBorderPartName = "PART_UnderlineBorder";
        private Border _underlineBorder;
        public static readonly DependencyProperty PlacementProperty =
            DependencyProperty.Register(nameof(Placement),
                                        typeof(Dock),
                                        typeof(UnderLine),
                                        new PropertyMetadata(default(Dock), (o, e) => { (o as UnderLine)?.ApplyBorderProperties(); }));
        public Dock Placement
        {
            get { return (Dock)this.GetValue(PlacementProperty); }
            set { this.SetValue(PlacementProperty, value); }
        }
        public static readonly DependencyProperty LineThicknessProperty =
            DependencyProperty.Register(nameof(LineThickness),
                                        typeof(double),
                                        typeof(UnderLine),
                                        new PropertyMetadata(1d, (o, e) => { (o as UnderLine)?.ApplyBorderProperties(); }));
        public double LineThickness
        {
            get { return (double)this.GetValue(LineThicknessProperty); }
            set { this.SetValue(LineThicknessProperty, value); }
        }
        public static readonly DependencyProperty LineExtentProperty =
            DependencyProperty.Register(nameof(LineExtent),
                                        typeof(double),
                                        typeof(UnderLine),
                                        new PropertyMetadata(Double.NaN, (o, e) => { (o as UnderLine)?.ApplyBorderProperties(); }));
        public double LineExtent
        {
            get { return (double)this.GetValue(LineExtentProperty); }
            set { this.SetValue(LineExtentProperty, value); }
        }
        static UnderLine()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(UnderLine), new FrameworkPropertyMetadata(typeof(UnderLine)));
        }
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            this._underlineBorder = this.GetTemplateChild(UnderlineBorderPartName) as Border;
            this.ApplyBorderProperties();
        }
        private void ApplyBorderProperties()
        {
            if (this._underlineBorder == null)
            {
                return;
            }
            this._underlineBorder.Height = Double.NaN;
            this._underlineBorder.Width = Double.NaN;
            this._underlineBorder.BorderThickness = new Thickness();
            switch (this.Placement)
            {
                case Dock.Left:
                    this._underlineBorder.Width = this.LineExtent;
                    this._underlineBorder.BorderThickness = new Thickness(this.LineThickness, 0d, 0d, 0d);
                    break;
                case Dock.Top:
                    this._underlineBorder.Height = this.LineExtent;
                    this._underlineBorder.BorderThickness = new Thickness(0d, this.LineThickness, 0d, 0d);
                    break;
                case Dock.Right:
                    this._underlineBorder.Width = this.LineExtent;
                    this._underlineBorder.BorderThickness = new Thickness(0d, 0d, this.LineThickness, 0d);
                    break;
                case Dock.Bottom:
                    this._underlineBorder.Height = this.LineExtent;
                    this._underlineBorder.BorderThickness = new Thickness(0d, 0d, 0d, this.LineThickness);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            this.InvalidateVisual();
        }
    }
}