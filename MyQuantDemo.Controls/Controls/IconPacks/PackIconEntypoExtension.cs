using System.Windows.Markup;

namespace MyQuantDemo.Controls.IconPacks
{
    [MarkupExtensionReturnType(typeof(PackIconEntypo))]
    public class EntypoExtension : PackIconExtension<PackIconEntypo, PackIconEntypoKind>
    {
        public EntypoExtension()
        {
        }
        public EntypoExtension(PackIconEntypoKind kind) : base(kind)
        {
        }
    }
}