using System.Collections.Generic;
using System.Windows;

namespace MyQuantDemo.Controls.MouseWheel.Windows
{
    public static class InputElementExtensions
    {
        public static void RaiseEvent(this IInputElement source, IEnumerable<RoutedEventArgs> args)
        {
            foreach (var e in args)
            {
                source.RaiseEvent(e);
            }
        }
    }
}
