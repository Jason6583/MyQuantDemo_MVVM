using System.Windows;

namespace MyQuantDemo.Dock.Themes
{
    public abstract class DictionaryTheme : Theme
    {
        public DictionaryTheme()
        {
        }
        public DictionaryTheme(ResourceDictionary themeResourceDictionary)
        {
            this.ThemeResourceDictionary = themeResourceDictionary;
        }
        public ResourceDictionary ThemeResourceDictionary
        {
            get;
            private set;
        }
        public override Uri GetResourceUri()
        {
            return null;
        }
    }
}