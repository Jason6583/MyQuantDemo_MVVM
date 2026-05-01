using MyQuantDemo.Dock.Layout;
using System.Windows.Data;
using System.Windows.Controls;

namespace MyQuantDemo.Dock.Converters
{
    [ValueConversion(typeof(AnchorSide), typeof(Orientation))]
    public class AnchorSideToOrientationConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            AnchorSide side = (AnchorSide)value;
            if (side == AnchorSide.Left ||
                side == AnchorSide.Right)
                return Orientation.Vertical;
            return Orientation.Horizontal;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}