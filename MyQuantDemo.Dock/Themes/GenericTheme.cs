using System;
namespace MyQuantDemo.Dock.Themes
{
    public class GenericTheme : Theme
    {
        public override Uri GetResourceUri()
        {
            return new Uri(
                "/MyQuantDemo.Dock;component/Themes/generic.xaml",
                UriKind.Relative);
        }
    }
}