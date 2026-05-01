using System.Windows;
using System.Windows.Controls;

namespace MyQuantDemo.Controls
{
    public class MaterialDesignPivotItem : ContentControl
    {
        public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register("Header", typeof(string), typeof(MaterialDesignPivotItem), new PropertyMetadata(default(string)));
        public string Header
        {
            get { return (string)GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }
        static MaterialDesignPivotItem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MaterialDesignPivotItem), new FrameworkPropertyMetadata(typeof(MaterialDesignPivotItem)));
        }
        public MaterialDesignPivotItem()
        {
            RequestBringIntoView += (s, e) => { e.Handled = true; };
        }
    }
}