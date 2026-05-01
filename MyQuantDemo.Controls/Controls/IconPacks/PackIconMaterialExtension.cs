using System.Windows.Markup;

namespace MyQuantDemo.Controls.IconPacks
{
    [MarkupExtensionReturnType(typeof(PackIconMaterial))]
    public class MaterialExtension : PackIconExtension<PackIconMaterial, PackIconMaterialKind>
    {
        public MaterialExtension()
        {
        }

        public MaterialExtension(PackIconMaterialKind kind) : base(kind)
        {
        }
    }
}