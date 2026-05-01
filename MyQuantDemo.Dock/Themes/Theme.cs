using System.Windows;

namespace MyQuantDemo.Dock.Themes
{
    public abstract class Theme : DependencyObject
    {
        public Theme()
        {
        }
        public abstract Uri GetResourceUri();
    }
}