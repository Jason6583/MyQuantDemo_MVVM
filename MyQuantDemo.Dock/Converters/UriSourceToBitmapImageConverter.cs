using System.Windows.Data;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace MyQuantDemo.Dock.Converters
{
    public class UriSourceToBitmapImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value == null)
                return Binding.DoNothing;
            return new Image() { Source = new BitmapImage((Uri)value) };
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}