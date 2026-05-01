using System.Windows.Markup;

namespace MyQuantDemo.Controls.IconPacks
{
    [MarkupExtensionReturnType(typeof(PackIconModern))]
    public class ModernExtension : PackIconExtension<PackIconModern, PackIconModernKind>
    {
        public ModernExtension()
        {
        }

        public ModernExtension(PackIconModernKind kind) : base(kind)
        {
        }
    }
}