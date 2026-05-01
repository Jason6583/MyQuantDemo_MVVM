using System.Windows.Markup;

namespace MyQuantDemo.Controls.IconPacks
{
    [MarkupExtensionReturnType(typeof(PackIconFontAwesome))]
    public class FontAwesomeExtension : PackIconExtension<PackIconFontAwesome, PackIconFontAwesomeKind>
    {
        public FontAwesomeExtension()
        {
        }

        public FontAwesomeExtension(PackIconFontAwesomeKind kind) : base(kind)
        {
        }
    }
}