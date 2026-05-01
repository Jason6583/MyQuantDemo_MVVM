using System.Windows.Markup;

namespace MyQuantDemo.Controls.IconPacks
{
    [MarkupExtensionReturnType(typeof(PackIconOcticons))]
    public class OcticonsExtension : PackIconExtension<PackIconOcticons, PackIconOcticonsKind>
    {
        public OcticonsExtension()
        {
        }

        public OcticonsExtension(PackIconOcticonsKind kind) : base(kind)
        {
        }
    }
}